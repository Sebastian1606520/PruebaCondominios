using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Common.Extensions;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

public class DomicilioHabitantesController : Controller
{
    private readonly ApplicationDbContext _context;

    public DomicilioHabitantesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // =========================================================
    // INDEX
    // =========================================================

    public async Task<IActionResult> Index()
    {
        var relaciones = _context.DomicilioHabitantes
            .Include(dh => dh.Domicilio)
                .ThenInclude(d => d.Bloque)
            .Include(dh => dh.Habitante)
            .Where(dh => dh.Estado == EstadosGlobales.Activo)
            .AsQueryable();

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null)
            {
                return Forbid();
            }

            relaciones = relaciones.Where(dh =>
                dh.Domicilio != null &&
                dh.Domicilio.Bloque != null &&
                dh.Domicilio.Bloque.IdCondominio ==
                    idCondominio.Value);
        }

        return View(await relaciones.ToListAsync());
    }

    // =========================================================
    // DETAILS
    // =========================================================

    public async Task<IActionResult> Details(
        int? iddomiciliohabitante)
    {
        if (iddomiciliohabitante == null)
        {
            return NotFound();
        }

        var relacion = await _context.DomicilioHabitantes
            .Include(dh => dh.Domicilio)
                .ThenInclude(d => d.Bloque)
            .Include(dh => dh.Habitante)
            .FirstOrDefaultAsync(dh =>
                dh.IdDomicilioHabitante ==
                    iddomiciliohabitante &&
                dh.Estado == EstadosGlobales.Activo);

        if (relacion == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                relacion.Domicilio == null ||
                relacion.Domicilio.Bloque == null ||
                relacion.Domicilio.Bloque.IdCondominio !=
                    idCondominio.Value)
            {
                return Forbid();
            }
        }

        return View(relacion);
    }

    // =========================================================
    // CREATE - GET
    // =========================================================

    public IActionResult Create()
    {
        return View();
    }

    // =========================================================
    // CREATE - POST
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("IdDomicilioHabitante,IdDomicilio,IdHabitante,EsTitular,TotalHabitantes,FechaRegistro,EstadoOcupacion")]
        DomicilioHabitantes domiciliohabitantes)
    {
        var domicilio = await _context.Domicilios
            .Include(d => d.Bloque)
            .FirstOrDefaultAsync(d =>
                d.IdDomicilio == domiciliohabitantes.IdDomicilio &&
                d.Estado == EstadosGlobales.Activo);

        if (domicilio == null)
        {
            ModelState.AddModelError(
                "IdDomicilio",
                "Debe seleccionar un domicilio válido."
            );
        }
        else if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                domicilio.Bloque == null ||
                domicilio.Bloque.IdCondominio !=
                    idCondominio.Value)
            {
                return Forbid();
            }
        }

        var habitante = await _context.Habitantes
            .FirstOrDefaultAsync(h =>
                h.IdHabitante ==
                    domiciliohabitantes.IdHabitante &&
                h.Estado == EstadosGlobales.Activo);

        if (habitante == null)
        {
            ModelState.AddModelError(
                "IdHabitante",
                "Debe seleccionar un habitante válido."
            );
        }

        if (ModelState.IsValid)
        {
            domiciliohabitantes.Estado =
                EstadosGlobales.Activo;

            if (domiciliohabitantes.FechaRegistro ==
                default)
            {
                domiciliohabitantes.FechaRegistro =
                    DateTime.Today;
            }

            _context.DomicilioHabitantes.Add(
                domiciliohabitantes);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(domiciliohabitantes);
    }

    // =========================================================
    // EDIT - GET
    // =========================================================

    public async Task<IActionResult> Edit(
        int? iddomiciliohabitante)
    {
        if (iddomiciliohabitante == null)
        {
            return NotFound();
        }

        var relacion = await _context.DomicilioHabitantes
            .Include(dh => dh.Domicilio)
                .ThenInclude(d => d.Bloque)
            .FirstOrDefaultAsync(dh =>
                dh.IdDomicilioHabitante ==
                    iddomiciliohabitante &&
                dh.Estado == EstadosGlobales.Activo);

        if (relacion == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                relacion.Domicilio == null ||
                relacion.Domicilio.Bloque == null ||
                relacion.Domicilio.Bloque.IdCondominio !=
                    idCondominio.Value)
            {
                return Forbid();
            }
        }

        return View(relacion);
    }

    // =========================================================
    // EDIT - POST
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? iddomiciliohabitante,
        [Bind("IdDomicilioHabitante,IdDomicilio,IdHabitante,EsTitular,TotalHabitantes,FechaRegistro,EstadoOcupacion")]
        DomicilioHabitantes domiciliohabitantes)
    {
        if (iddomiciliohabitante !=
            domiciliohabitantes.IdDomicilioHabitante)
        {
            return NotFound();
        }

        var existente = await _context.DomicilioHabitantes
            .Include(dh => dh.Domicilio)
                .ThenInclude(d => d.Bloque)
            .FirstOrDefaultAsync(dh =>
                dh.IdDomicilioHabitante ==
                    iddomiciliohabitante &&
                dh.Estado == EstadosGlobales.Activo);

        if (existente == null)
        {
            return NotFound();
        }

        // Verificar el domicilio actual
        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                existente.Domicilio == null ||
                existente.Domicilio.Bloque == null ||
                existente.Domicilio.Bloque.IdCondominio !=
                    idCondominio.Value)
            {
                return Forbid();
            }
        }

        // Verificar el nuevo domicilio
        var nuevoDomicilio = await _context.Domicilios
            .Include(d => d.Bloque)
            .FirstOrDefaultAsync(d =>
                d.IdDomicilio ==
                    domiciliohabitantes.IdDomicilio &&
                d.Estado == EstadosGlobales.Activo);

        if (nuevoDomicilio == null)
        {
            ModelState.AddModelError(
                "IdDomicilio",
                "Debe seleccionar un domicilio válido."
            );
        }
        else if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                nuevoDomicilio.Bloque == null ||
                nuevoDomicilio.Bloque.IdCondominio !=
                    idCondominio.Value)
            {
                return Forbid();
            }
        }

        var habitante = await _context.Habitantes
            .FirstOrDefaultAsync(h =>
                h.IdHabitante ==
                    domiciliohabitantes.IdHabitante &&
                h.Estado == EstadosGlobales.Activo);

        if (habitante == null)
        {
            ModelState.AddModelError(
                "IdHabitante",
                "Debe seleccionar un habitante válido."
            );
        }

        if (ModelState.IsValid)
        {
            existente.IdDomicilio =
                domiciliohabitantes.IdDomicilio;

            existente.IdHabitante =
                domiciliohabitantes.IdHabitante;

            existente.EsTitular =
                domiciliohabitantes.EsTitular;

            existente.TotalHabitantes =
                domiciliohabitantes.TotalHabitantes;

            existente.FechaRegistro =
                domiciliohabitantes.FechaRegistro;

            existente.EstadoOcupacion =
                domiciliohabitantes.EstadoOcupacion;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(domiciliohabitantes);
    }

    // =========================================================
    // DELETE - GET
    // =========================================================

    public async Task<IActionResult> Delete(
        int? iddomiciliohabitante)
    {
        if (iddomiciliohabitante == null)
        {
            return NotFound();
        }

        var relacion = await _context.DomicilioHabitantes
            .Include(dh => dh.Domicilio)
                .ThenInclude(d => d.Bloque)
            .Include(dh => dh.Habitante)
            .FirstOrDefaultAsync(dh =>
                dh.IdDomicilioHabitante ==
                    iddomiciliohabitante &&
                dh.Estado == EstadosGlobales.Activo);

        if (relacion == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                relacion.Domicilio == null ||
                relacion.Domicilio.Bloque == null ||
                relacion.Domicilio.Bloque.IdCondominio !=
                    idCondominio.Value)
            {
                return Forbid();
            }
        }

        return View(relacion);
    }

    // =========================================================
    // DELETE - POST
    // =========================================================

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int? iddomiciliohabitante)
    {
        if (iddomiciliohabitante == null)
        {
            return NotFound();
        }

        var relacion = await _context.DomicilioHabitantes
            .Include(dh => dh.Domicilio)
                .ThenInclude(d => d.Bloque)
            .FirstOrDefaultAsync(dh =>
                dh.IdDomicilioHabitante ==
                    iddomiciliohabitante &&
                dh.Estado == EstadosGlobales.Activo);

        if (relacion == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                relacion.Domicilio == null ||
                relacion.Domicilio.Bloque == null ||
                relacion.Domicilio.Bloque.IdCondominio !=
                    idCondominio.Value)
            {
                return Forbid();
            }
        }

        // Eliminación lógica
        relacion.Estado = EstadosGlobales.Inactivo;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool DomicilioHabitantesExists(
        int? iddomiciliohabitante)
    {
        return _context.DomicilioHabitantes
            .Any(e =>
                e.IdDomicilioHabitante ==
                    iddomiciliohabitante);
    }
}