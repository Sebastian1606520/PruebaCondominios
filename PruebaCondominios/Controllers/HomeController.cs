using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Common.Extensions;
using PruebaCondominios.Data;
using PruebaCondominios.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace PruebaCondominios.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var accesoGlobal = User.TieneAccesoGlobal();
            var idCondominio = User.ObtenerIdCondominio();

            if (!accesoGlobal && idCondominio == null)
            {
                return Forbid();
            }

            var idUsuarioTexto = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(idUsuarioTexto, out int idUsuario);

            var rolesUsuario = await _context.UsuariosRoles
                .Include(ur => ur.Rol)
                .Where(ur => ur.IdUsuario == idUsuario && ur.Rol != null)
                .Select(ur => ur.Rol!.Nombre.ToLower())
                .ToListAsync();

            string perfil = "Admin";
            if (!accesoGlobal)
            {
                if (rolesUsuario.Any(r => r.Contains("contad") || r.Contains("finanz")))
                {
                    perfil = "Contador";
                }
                else if (rolesUsuario.Any(r => r.Contains("inquilin") || r.Contains("resident") || r.Contains("habitant")))
                {
                    perfil = "Residente";
                }
            }

            var domiciliosQuery = _context.Domicilios
                .Include(d => d.Bloque)
                .Include(d => d.DomicilioHabitantes)
                .Where(d => d.Estado == EstadosGlobales.Activo);

            if (!accesoGlobal && idCondominio != null)
            {
                domiciliosQuery = domiciliosQuery.Where(d =>
                    d.Bloque != null && d.Bloque.IdCondominio == idCondominio.Value);
            }

            var domicilios = await domiciliosQuery.AsNoTracking().ToListAsync();

            var totalDomicilios = domicilios.Count;
            var ocupados = domicilios.Count(d =>
                d.DomicilioHabitantes != null &&
                d.DomicilioHabitantes.Any(dh => dh.Estado == EstadosGlobales.Activo));
            var libres = totalDomicilios - ocupados;

            var cuotasQuery = _context.Cuotas
                .Include(c => c.Domicilio)
                    .ThenInclude(d => d!.Bloque)
                .Where(c => c.Estado == EstadosGlobales.Activo);

            if (!accesoGlobal && idCondominio != null)
            {
                cuotasQuery = cuotasQuery.Where(c =>
                    c.Domicilio != null &&
                    c.Domicilio.Bloque != null &&
                    c.Domicilio.Bloque.IdCondominio == idCondominio.Value);
            }

            var totalCuotas = await cuotasQuery.CountAsync();

            var arriendosQuery = _context.ArriendosAreaComun
                .Include(a => a.AreaComun)
                .Where(a => a.Estado == EstadosGlobales.Activo);

            if (!accesoGlobal && idCondominio != null)
            {
                arriendosQuery = arriendosQuery.Where(a =>
                    a.AreaComun != null &&
                    a.AreaComun.IdCondominio == idCondominio.Value);
            }

            var totalArriendos = await arriendosQuery.CountAsync();

            ViewBag.PerfilInicio = perfil;
            ViewBag.NombreUsuario = User.Identity?.Name ?? "Usuario";
            ViewBag.TotalDomicilios = totalDomicilios;
            ViewBag.DomiciliosOcupados = ocupados;
            ViewBag.DomiciliosLibres = libres;
            ViewBag.TotalCuotas = totalCuotas;
            ViewBag.TotalArriendos = totalArriendos;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}