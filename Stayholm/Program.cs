using Stayholm.Services.Abstract;
using Stayholm.Services.Concrete;
using Stayholm.Settings;
using Stayholm.Services.Abstract;
using Stayholm.Services.Concrete;
using Stayholm.Settings;

var builder = WebApplication.CreateBuilder(args);

// 1) appsettings.json → DatabaseSettings (IOptions<DatabaseSettings> olarak enjekte edilir)
builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("DatabaseSettingsKey"));

// 2) AutoMapper — projedeki tüm Profile sınıflarını tarar
builder.Services.AddAutoMapper(typeof(Program));

// 3) Servisler
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
// İleride: IHouseService, IReviewService, IReservationService, IAppUserService ... aynı şekilde

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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

