using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Common.Extensions;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

public class BloquesController : Controller
{
    private readonly ApplicationDbContext _context;

    public BloquesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // =========================================================
    // INDEX
    // =========================================================

    public async Task<IActionResult> Index()
    {
        var bloques = _context.Bloques
            .Where(b => b.Estado == EstadosGlobales.Activo)
            .Include(b => b.Condominio)
            .AsQueryable();

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null)
            {
                return Forbid();
            }

            bloques = bloques.Where(b =>
                b.IdCondominio == idCondominio.Value);
        }

        return View(await bloques.ToListAsync());
    }

    // =========================================================
    // DETAILS
    // =========================================================

    public async Task<IActionResult> Details(int? idbloque)
    {
        if (idbloque == null)
        {
            return NotFound();
        }

        var bloque = await _context.Bloques
            .Include(b => b.Condominio)
            .FirstOrDefaultAsync(b =>
                b.IdBloque == idbloque &&
                b.Estado == EstadosGlobales.Activo);

        if (bloque == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                bloque.IdCondominio != idCondominio.Value)
            {
                return Forbid();
            }
        }

        return View(bloque);
    }

    // =========================================================
    // CREATE - GET
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var bloque = new Bloque
        {
            Estado = EstadosGlobales.Activo,
            FechaRegistro = DateTime.Now
        };

        if (User.TieneAccesoGlobal())
        {
            var condominios = await _context.Condominios
                .Where(c => c.Estado == EstadosGlobales.Activo)
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            ViewBag.Condominios = new SelectList(
                condominios,
                "IdCondominio",
                "Nombre"
            );
        }
        else
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null)
            {
                return Forbid();
            }

            var condominio = await _context.Condominios
                .FirstOrDefaultAsync(c =>
                    c.IdCondominio == idCondominio.Value &&
                    c.Estado == EstadosGlobales.Activo);

            if (condominio == null)
            {
                return Forbid();
            }

            bloque.IdCondominio = condominio.IdCondominio;

            ViewBag.NombreCondominio = condominio.Nombre;
        }

        return View(bloque);
    }

    // =========================================================
    // CREATE - POST
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nombre,Descripcion,NumeroPisos,NumeroDepartamentos,IdCondominio")]
        Bloque bloque)
    {
        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null)
            {
                return Forbid();
            }

            // Nunca confiar en el IdCondominio enviado
            // desde el formulario.
            bloque.IdCondominio = idCondominio.Value;
        }

        var condominio = await _context.Condominios
            .FirstOrDefaultAsync(c =>
                c.IdCondominio == bloque.IdCondominio &&
                c.Estado == EstadosGlobales.Activo);

        if (condominio == null)
        {
            ModelState.AddModelError(
                "IdCondominio",
                "Debe seleccionar un condominio válido."
            );
        }

        if (ModelState.IsValid)
        {
            bloque.Estado = EstadosGlobales.Activo;
            bloque.FechaRegistro = DateTime.Now;

            _context.Bloques.Add(bloque);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await CargarCondominios(bloque.IdCondominio);

        return View(bloque);
    }

    // =========================================================
    // EDIT - GET
    // =========================================================

    public async Task<IActionResult> Edit(int? idbloque)
    {
        if (idbloque == null)
        {
            return NotFound();
        }

        var bloque = await _context.Bloques
            .Include(b => b.Condominio)
            .FirstOrDefaultAsync(b =>
                b.IdBloque == idbloque &&
                b.Estado == EstadosGlobales.Activo);

        if (bloque == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                bloque.IdCondominio != idCondominio.Value)
            {
                return Forbid();
            }
        }

        return View(bloque);
    }

    // =========================================================
    // EDIT - POST
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? idbloque,
        [Bind("IdBloque,Nombre,Descripcion,NumeroPisos,NumeroDepartamentos")]
        Bloque bloque)
    {
        if (idbloque != bloque.IdBloque)
        {
            return NotFound();
        }

        var bloqueExistente = await _context.Bloques
            .FirstOrDefaultAsync(b =>
                b.IdBloque == idbloque &&
                b.Estado == EstadosGlobales.Activo);

        if (bloqueExistente == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                bloqueExistente.IdCondominio != idCondominio.Value)
            {
                return Forbid();
            }
        }

        if (ModelState.IsValid)
        {
            bloqueExistente.Nombre = bloque.Nombre;
            bloqueExistente.Descripcion = bloque.Descripcion;
            bloqueExistente.NumeroPisos = bloque.NumeroPisos;
            bloqueExistente.NumeroDepartamentos =
                bloque.NumeroDepartamentos;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(bloque);
    }

    // =========================================================
    // DELETE - GET
    // =========================================================

    public async Task<IActionResult> Delete(int? idbloque)
    {
        if (idbloque == null)
        {
            return NotFound();
        }

        var bloque = await _context.Bloques
            .Include(b => b.Condominio)
            .FirstOrDefaultAsync(b =>
                b.IdBloque == idbloque &&
                b.Estado == EstadosGlobales.Activo);

        if (bloque == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                bloque.IdCondominio != idCondominio.Value)
            {
                return Forbid();
            }
        }

        return View(bloque);
    }

    // =========================================================
    // DELETE - POST
    // =========================================================

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idbloque)
    {
        if (idbloque == null)
        {
            return NotFound();
        }

        var bloque = await _context.Bloques
            .FirstOrDefaultAsync(b =>
                b.IdBloque == idbloque &&
                b.Estado == EstadosGlobales.Activo);

        if (bloque == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                bloque.IdCondominio != idCondominio.Value)
            {
                return Forbid();
            }
        }

        bloque.Estado = EstadosGlobales.Inactivo;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // =========================================================
    // AUXILIAR
    // =========================================================

    private async Task CargarCondominios(int? idSeleccionado = null)
    {
        var condominios = await _context.Condominios
            .Where(c => c.Estado == EstadosGlobales.Activo)
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        ViewBag.Condominios = new SelectList(
            condominios,
            "IdCondominio",
            "Nombre",
            idSeleccionado
        );
    }
}