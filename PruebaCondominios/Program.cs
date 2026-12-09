using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Data;
using PruebaCondominios.Models;
using PruebaCondominios.Services;


var builder = WebApplication.CreateBuilder(args);

// ========================================
// CONFIGURACIÓN DE ENTITY FRAMEWORK CORE
// ========================================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// ========================================
// CONFIGURACIÓN DE MVC
// ========================================
builder.Services.AddControllersWithViews();

// ========================================
// CONFIGURACIÓN DE AUTENTICACIÓN
// ========================================
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// ========================================
// CONFIGURACIÓN DE AUTORIZACIÓN
// ========================================
builder.Services.AddAuthorization();

// ========================================
// CONFIGURACIÓN PARA CONTRASEÑAS
// ========================================
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();


// Inyección de dependencias para el servicio de cuotas y el worker
builder.Services.AddScoped<ICuotaService, CuotaService>();
builder.Services.AddHostedService<EmisionCuotasWorker>();


var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<
    PruebaCondominios.Models.Usuario>();

var usuarioTemporal = new PruebaCondominios.Models.Usuario();

string hash = hasher.HashPassword(usuarioTemporal, "1234");

Console.WriteLine("HASH GENERADO: " + hash);


var app = builder.Build();

// ========================================
// CONFIGURACIÓN DEL PIPELINE HTTP
// ========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

// ========================================
// AUTENTICACIÓN Y AUTORIZACIÓN
// ========================================

app.UseAuthentication();

app.UseAuthorization();

// ========================================
// RUTA PRINCIPAL DE MVC
// ========================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();