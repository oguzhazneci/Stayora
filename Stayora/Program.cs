using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Stayora.Settings;
using Stayora.Services.Abstract;
using Stayora.Services.Concrete;
var builder = WebApplication.CreateBuilder(args);

// MongoDB ayarları: appsettings'ten okunur, uygulama açılırken doğrulanır
builder.Services.AddOptions<MongoDbSettings>()
    .Bind(builder.Configuration.GetSection("MongoDbSettings"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// AutoMapper: Profile sınıfları bu assembly'de aranır; lisans anahtarı User Secrets / ortam değişkeninden
builder.Services.AddAutoMapper(cfg =>
{
    cfg.LicenseKey = builder.Configuration["AutoMapper:LicenseKey"];
}, typeof(Program));

// Tek MongoClient (bağlantı havuzu uygulama boyunca paylaşılır)
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});

// Tek IMongoDatabase (StayoraDb)
builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase(settings.DatabaseName);
});

// Servisler (her HTTP isteği için bir örnek)
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IHouseService, HouseService>();
builder.Services.AddScoped<ICityService, CityService>();
builder.Services.AddScoped<IReviewService, ReviewService>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
