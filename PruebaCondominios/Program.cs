using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Data;
using PruebaCondominios.Models;
using PruebaCondominios.Services;
using PruebaCondominios.Utilitarios;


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

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await PruebaCondominios.Utilitarios.InicializadorDatos.InicializarAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al inicializar la base de datos o los datos iniciales.");
    }
}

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