using BookTracker.Data;
using BookTracker.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Entity Framework ve SQLite yapılandırması
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Data Source=BookTracker.db";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// ASP.NET Core Identity yapılandırması
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Şifre gereksinimleri
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    
    // Kullanıcı gereksinimleri
    options.User.RequireUniqueEmail = true;
    
    // Hesap kilitleme ayarları
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// HttpClient servisi (Google Books API için)
builder.Services.AddHttpClient();

// Custom servisler
builder.Services.AddScoped<BookTracker.Services.RoleSeederService>();
builder.Services.AddScoped<BookTracker.Services.GoogleBooksService>();

// MVC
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
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Admin specific route - /Admin direkt Admin Dashboard'a gider
app.MapControllerRoute(
    name: "admin_dashboard",
    pattern: "Admin",
    defaults: new { area = "Admin", controller = "Admin", action = "Index" });

// Admin Area routes - Diğer admin sayfaları için
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller}/{action=Index}/{id?}");

// Default route - Sonra varsayılan routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Rolleri ve varsayılan admin kullanıcısını oluştur
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<BookTracker.Services.RoleSeederService>();
    await seeder.SeedAsync();
}

app.Run();
