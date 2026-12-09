using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

namespace PruebaCondominios.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public AccountController(
            ApplicationDbContext context,
            IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // ============================================================
        // LOGIN NORMAL - GET
        // ============================================================

        [HttpGet]
        public IActionResult Login()
        {
            ViewBag.EsAdministrador = false;

            return View();
        }


        // ============================================================
        // VERIFICAR USUARIO Y TRAER CONDOMINIOS
        // ============================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TraerPermiso(
            string Username,
            string Password)
        {
            // Validar usuario
            if (string.IsNullOrWhiteSpace(Username))
            {
                return Json(new
                {
                    success = false,
                    message = "Ingrese el nombre de usuario."
                });
            }

            // Validar contraseña
            if (string.IsNullOrWhiteSpace(Password))
            {
                return Json(new
                {
                    success = false,
                    message = "Ingrese la contraseña."
                });
            }


            // ========================================================
            // BUSCAR USUARIO
            // ========================================================

            var usuario = await _context.Usuarios

                .Include(u => u.UsuariosRoles)
                    .ThenInclude(ur => ur.Rol)

                .Include(u => u.UsuariosCondominios)
                    .ThenInclude(uc => uc.Condominio)

                .FirstOrDefaultAsync(u =>
                    u.Username == Username &&
                    u.Estado == EstadosGlobales.Activo);


            // Usuario no encontrado
            if (usuario == null)
            {
                return Json(new
                {
                    success = false,
                    message = "El usuario o la contraseña son incorrectos."
                });
            }


            // ========================================================
            // VERIFICAR CONTRASEÑA
            // ========================================================

            var resultado =
                _passwordHasher.VerifyHashedPassword(
                    usuario,
                    usuario.PasswordHash,
                    Password);


            if (resultado == PasswordVerificationResult.Failed)
            {
                return Json(new
                {
                    success = false,
                    message = "El usuario o la contraseña son incorrectos."
                });
            }


            // ========================================================
            // OBTENER ROL
            // ========================================================

            var rol = usuario.UsuariosRoles
                .Select(ur => ur.Rol)
                .FirstOrDefault();


            // ========================================================
            // COMPROBAR ADMINISTRADOR
            // ========================================================

            if (rol != null &&
                rol.Nombre.Equals(
                    "Administrador",
                    StringComparison.OrdinalIgnoreCase))
            {
                return Json(new
                {
                    success = false,
                    message =
                        "Los administradores deben utilizar el acceso de administrador."
                });
            }


            // ========================================================
            // OBTENER CONDOMINIOS DEL USUARIO
            // ========================================================

            var condominios = usuario.UsuariosCondominios

                .Where(uc =>
                    uc.Condominio != null &&
                    uc.Condominio.Estado ==
                        EstadosGlobales.Activo)

                .Select(uc => new
                {
                    id = uc.Condominio!.IdCondominio,

                    nombre = uc.Condominio.Nombre
                })

                .OrderBy(c => c.nombre)

                .ToList();


            // ========================================================
            // COMPROBAR SI TIENE CONDOMINIOS
            // ========================================================

            if (!condominios.Any())
            {
                return Json(new
                {
                    success = false,
                    message =
                        "El usuario no tiene condominios asignados."
                });
            }


            // ========================================================
            // RESPUESTA
            // ========================================================

            return Json(new
            {
                success = true,

                usuario = new
                {
                    id = usuario.IdUsuario,
                    username = usuario.Username,
                    nombre = usuario.Nombre,
                    rol = rol?.Nombre
                },

                condominios = condominios
            });
        }


        // ============================================================
        // LOGIN NORMAL - POST
        // ============================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string Username,
            string Password,
            int? IdCondominio)
        {
            ViewBag.EsAdministrador = false;


            // ========================================================
            // VALIDAR CAMPOS
            // ========================================================

            if (string.IsNullOrWhiteSpace(Username))
            {
                ModelState.AddModelError(
                    "Username",
                    "Ingrese el nombre de usuario.");
            }


            if (string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError(
                    "Password",
                    "Ingrese la contraseña.");
            }


            if (!IdCondominio.HasValue)
            {
                ModelState.AddModelError(
                    "IdCondominio",
                    "Seleccione un condominio.");
            }


            if (!ModelState.IsValid)
            {
                return View();
            }


            // ========================================================
            // BUSCAR USUARIO
            // ========================================================

            var usuario = await _context.Usuarios

                .Include(u => u.UsuariosRoles)
                    .ThenInclude(ur => ur.Rol)

                .FirstOrDefaultAsync(u =>
                    u.Username == Username &&
                    u.Estado == EstadosGlobales.Activo);


            if (usuario == null)
            {
                ModelState.AddModelError(
                    "",
                    "El usuario o la contraseña son incorrectos.");

                return View();
            }


            // ========================================================
            // VERIFICAR CONTRASEÑA
            // ========================================================

            var resultado =
                _passwordHasher.VerifyHashedPassword(
                    usuario,
                    usuario.PasswordHash,
                    Password);


            if (resultado == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    "",
                    "El usuario o la contraseña son incorrectos.");

                return View();
            }


            // ========================================================
            // OBTENER ROL
            // ========================================================

            var rol = usuario.UsuariosRoles
                .Select(ur => ur.Rol)
                .FirstOrDefault();


            // ========================================================
            // COMPROBAR ADMINISTRADOR
            // ========================================================

            if (rol != null &&
                rol.Nombre.Equals(
                    "Administrador",
                    StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                    "",
                    "Los administradores deben utilizar el acceso de administrador.");

                return View();
            }


            // ========================================================
            // BUSCAR CONDOMINIO
            // ========================================================

            var condominio = await _context.Condominios

                .FirstOrDefaultAsync(c =>
                    c.IdCondominio == IdCondominio.Value &&
                    c.Estado == EstadosGlobales.Activo);


            if (condominio == null)
            {
                ModelState.AddModelError(
                    "IdCondominio",
                    "El condominio seleccionado no existe.");

                return View();
            }


            // ========================================================
            // COMPROBAR ACCESO AL CONDOMINIO
            // ========================================================

            bool tieneAcceso =
                await _context.UsuariosCondominios

                    .AnyAsync(uc =>
                        uc.IdUsuario == usuario.IdUsuario &&
                        uc.IdCondominio == IdCondominio.Value);


            if (!tieneAcceso)
            {
                ModelState.AddModelError(
                    "IdCondominio",
                    "No tiene acceso a este condominio.");

                return View();
            }


            // ========================================================
            // CREAR SESIÓN
            // ========================================================

            await IniciarSesion(
                usuario,
                rol,
                condominio.IdCondominio,
                condominio.Nombre,
                false);


            return RedirectToAction(
                "Index",
                "Home");
        }


        // ============================================================
        // LOGIN ADMINISTRADOR - GET
        // ============================================================

        [HttpGet]
        public IActionResult AdminLogin()
        {
            ViewBag.EsAdministrador = true;

            return View("Login");
        }


        // ============================================================
        // LOGIN ADMINISTRADOR - POST
        // ============================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminLogin(
            string Username,
            string Password)
        {
            ViewBag.EsAdministrador = true;


            // ========================================================
            // VALIDAR USUARIO
            // ========================================================

            if (string.IsNullOrWhiteSpace(Username))
            {
                ModelState.AddModelError(
                    "Username",
                    "Ingrese el nombre de usuario.");
            }


            // ========================================================
            // VALIDAR CONTRASEÑA
            // ========================================================

            if (string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError(
                    "Password",
                    "Ingrese la contraseña.");
            }


            if (!ModelState.IsValid)
            {
                return View("Login");
            }


            // ========================================================
            // BUSCAR USUARIO
            // ========================================================

            var usuario = await _context.Usuarios

                .Include(u => u.UsuariosRoles)
                    .ThenInclude(ur => ur.Rol)

                .FirstOrDefaultAsync(u =>
                    u.Username == Username &&
                    u.Estado == EstadosGlobales.Activo);


            if (usuario == null)
            {
                ModelState.AddModelError(
                    "",
                    "El usuario o la contraseña son incorrectos.");

                return View("Login");
            }


            // ========================================================
            // VERIFICAR CONTRASEÑA
            // ========================================================

            var resultado =
                _passwordHasher.VerifyHashedPassword(
                    usuario,
                    usuario.PasswordHash,
                    Password);


            if (resultado == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    "",
                    "El usuario o la contraseña son incorrectos.");

                return View("Login");
            }


            // ========================================================
            // OBTENER ROL
            // ========================================================

            var rol = usuario.UsuariosRoles
                .Select(ur => ur.Rol)
                .FirstOrDefault();


            // ========================================================
            // COMPROBAR ADMINISTRADOR
            // ========================================================

            if (rol == null ||
                !rol.Nombre.Equals(
                    "Administrador",
                    StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                    "",
                    "Este usuario no tiene permisos de administrador.");

                return View("Login");
            }


            // ========================================================
            // INICIAR SESIÓN GLOBAL
            // ========================================================

            await IniciarSesion(
                usuario,
                rol,
                null,
                null,
                true);


            return RedirectToAction(
                "Index",
                "Home");
        }


        // ============================================================
        // CERRAR SESIÓN
        // ============================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(
                nameof(Login));
        }


        // ============================================================
        // ACCESO DENEGADO
        // ============================================================

        public IActionResult AccessDenied()
        {
            return View();
        }


        // ============================================================
        // CREAR SESIÓN / CLAIMS
        // ============================================================

        private async Task IniciarSesion(
            Usuario usuario,
            Rol? rol,
            int? idCondominio,
            string? nombreCondominio,
            bool accesoGlobal)
        {
            var claims = new List<Claim>();


            // ID USUARIO
            claims.Add(
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.IdUsuario.ToString()));


            // USERNAME
            claims.Add(
                new Claim(
                    ClaimTypes.Name,
                    usuario.Username));


            // NOMBRE USUARIO
            claims.Add(
                new Claim(
                    "NombreUsuario",
                    usuario.Username));


            // EMAIL
            claims.Add(
                new Claim(
                    ClaimTypes.Email,
                    usuario.Email ?? ""));


            // ROL
            if (rol != null)
            {
                claims.Add(
                    new Claim(
                        ClaimTypes.Role,
                        rol.Nombre));
            }


            // ACCESO GLOBAL
            claims.Add(
                new Claim(
                    "AccesoGlobal",
                    accesoGlobal.ToString().ToLower()));


            // ========================================================
            // CONDOMINIO DEL USUARIO
            // ========================================================

            if (!accesoGlobal &&
                idCondominio.HasValue)
            {
                claims.Add(
                    new Claim(
                        "IdCondominio",
                        idCondominio.Value.ToString()));


                claims.Add(
                    new Claim(
                        "NombreCondominio",
                        nombreCondominio ?? ""));
            }


            // ========================================================
            // CREAR IDENTIDAD
            // ========================================================

            var identidad = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);


            var principal =
                new ClaimsPrincipal(identidad);


            // ========================================================
            // PROPIEDADES DE SESIÓN
            // ========================================================

            var propiedades =
                new AuthenticationProperties
                {
                    IsPersistent = false,

                    ExpiresUtc =
                        DateTimeOffset.Now.AddHours(8)
                };


            // ========================================================
            // CREAR COOKIE
            // ========================================================

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                propiedades);
        }
    }
}