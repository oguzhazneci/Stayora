using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;
using Stayora;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;
using MongoDB.Driver;
using Stayora.Entities;
using Stayora.Settings;
using Stayora.Seeding;
using Stayora.Services.Abstract;
using Stayora.Services.Concrete;
using Stayora.Services;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Stayora.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<MongoDbSettings>().Bind(builder.Configuration.GetSection("MongoDbSettings")).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<CustomerSegmentSettings>().Bind(builder.Configuration.GetSection("CustomerSegments")).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<GeminiSettings>().Bind(builder.Configuration.GetSection(GeminiSettings.SectionName)).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<EmailSettings>().Bind(builder.Configuration.GetSection(EmailSettings.SectionName)).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddSingleton<IAiTextService, GeminiTextService>();
builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
builder.Services.AddSingleton<ReservationNotifier>();
builder.Services.AddSingleton<IReservationNotifier>(sp => sp.GetRequiredService<ReservationNotifier>());
builder.Services.AddScoped<ReservationEmailComposer>();
builder.Services.AddHostedService<ReservationEmailWorker>();
builder.Services.AddScoped<IStayAssistantService, StayAssistantService>();
builder.Services.AddScoped<IReviewInsightService, ReviewInsightService>();
builder.Services.AddScoped<ITranslationService, TranslationService>();
builder.Services.AddScoped<IReviewTranslationService, ReviewTranslationService>();
if (builder.Environment.IsDevelopment()) builder.Services.AddHostedService<ReviewTranslationWarmup>();
builder.Services.AddSingleton<CustomerSegmentRules>();
builder.Services.AddAutoMapper(cfg => cfg.LicenseKey = builder.Configuration["AutoMapper:LicenseKey"], typeof(Program));

builder.Services.AddSingleton<IMongoClient>(sp => new MongoClient(sp.GetRequiredService<IOptions<MongoDbSettings>>().Value.ConnectionString));
builder.Services.AddSingleton<IMongoDatabase>(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(sp.GetRequiredService<IOptions<MongoDbSettings>>().Value.DatabaseName));

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IHouseService, HouseService>();
builder.Services.AddScoped<IDistrictService, DistrictService>();
builder.Services.AddScoped<IAmenityService, AmenityService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IStayCatalogService, StayCatalogService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IExcelExportService, ExcelExportService>();
builder.Services.AddScoped<IReservationPdfService, ReservationPdfService>();
PdfSetup.Configure();
builder.Services.AddSingleton<IPasswordHasher<Admin>, PasswordHasher<Admin>>();
builder.Services.AddScoped<DataSeeder>();
builder.Services.AddSingleton<MongoIndexes>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.Cookie.Name = "Stayora.Admin";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    options.AddPolicy("booking", context => RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(10), QueueLimit = 0 }));
    options.AddPolicy("assistant", context => RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(10), QueueLimit = 0 }));
    options.OnRejected = async (context, cancellationToken) =>
    {
        var http = context.HttpContext;
        var policy = http.GetEndpoint()?.Metadata.GetMetadata<EnableRateLimitingAttribute>()?.PolicyName;
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter)) http.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();
        http.RequestServices.GetRequiredService<ILogger<Program>>().LogWarning("Rate limit exceeded for policy {Policy}.", policy);
        http.Response.ContentType = "text/plain; charset=utf-8";
        await http.Response.WriteAsync(http.RequestServices.GetRequiredService<IStringLocalizer<SharedResource>>()[policy switch { "booking" => "Booking.TooManyRequests", "assistant" => "Assistant.TooManyRequests", _ => "Account.TooManyAttempts" }], cancellationToken);
    };
});

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    string[] cultures = ["tr", "en", "it"];
    options.SetDefaultCulture("tr").AddSupportedCultures(cultures).AddSupportedUICultures(cultures);
    options.RequestCultureProviders = [new CookieRequestCultureProvider(), new AcceptLanguageHeaderRequestCultureProvider()];
});
builder.Services.AddControllersWithViews().AddDataAnnotationsLocalization(options => options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(SharedResource)));
builder.Services.AddOptions<MvcOptions>().Configure<IStringLocalizerFactory>((options, factory) =>
{
    var localizer = factory.Create(typeof(SharedResource));
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => localizer["Validation.ValueRequired"]);
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((value, _) => localizer["Validation.InvalidValue", value]);
    options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(_ => localizer["Validation.Number"]);
    var formFactory = options.ValueProviderFactories.OfType<FormValueProviderFactory>().First();
    options.ValueProviderFactories[options.ValueProviderFactories.IndexOf(formFactory)] = new InvariantFormValueProviderFactory();
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<DataSeeder>().SeedAsync(app.Configuration.GetValue<bool>("Seed:Reset"));
}

// After seeding, because a reset drops the collections together with their indexes.
await app.Services.GetRequiredService<MongoIndexes>().EnsureAsync();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseSecurityHeaders(app.Environment.IsDevelopment());
app.UseStatusCodePagesWithReExecute("/error/{0}");

app.UseHttpsRedirection();
app.UseRequestLocalization();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

app.Run();