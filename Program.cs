using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NewsPortal.Data;
using NewsPortal.Models;
using NewsPortal.Services;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------
// Configurar DBContext
// -----------------------------------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// -----------------------------------------
// Configurar ASP.NET Identity
// -----------------------------------------
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()   // <--- CORREGIDO
    .AddDefaultTokenProviders();

// -----------------------------------------
// Configurar Cookie Authentication
// -----------------------------------------
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
});

// -----------------------------------------
// Servicios de aplicación
// -----------------------------------------
builder.Services.AddScoped<SlugService>();
builder.Services.AddScoped<FileStorageService>();
builder.Services.AddScoped<NewsQueryService>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// -----------------------------------------
var app = builder.Build();

// -----------------------------------------
// Middleware
// -----------------------------------------
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// -----------------------------------------
// Rutas
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
