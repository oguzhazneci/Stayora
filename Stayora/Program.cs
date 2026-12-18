using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Stayora.Settings;
using Stayora.Seeding;
using Stayora.Services.Abstract;
using Stayora.Services.Concrete;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<MongoDbSettings>().Bind(builder.Configuration.GetSection("MongoDbSettings")).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddAutoMapper(cfg => cfg.LicenseKey = builder.Configuration["AutoMapper:LicenseKey"], typeof(Program));

builder.Services.AddSingleton<IMongoClient>(sp => new MongoClient(sp.GetRequiredService<IOptions<MongoDbSettings>>().Value.ConnectionString));
builder.Services.AddSingleton<IMongoDatabase>(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(sp.GetRequiredService<IOptions<MongoDbSettings>>().Value.DatabaseName));

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IHouseService, HouseService>();
builder.Services.AddScoped<IDistrictService, DistrictService>();
builder.Services.AddScoped<IAmenityService, AmenityService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<DataSeeder>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<DataSeeder>().SeedAsync(app.Configuration.GetValue<bool>("Seed:Reset"));
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

app.Run();