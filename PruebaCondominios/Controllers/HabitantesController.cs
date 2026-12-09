using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Common.Extensions;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

public class HabitantesController : Controller
{
    private readonly ApplicationDbContext _context;

    public HabitantesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // =========================================================
    // INDEX
    // =========================================================

    public async Task<IActionResult> Index()
    {
        var habitantes = await _context.Habitantes
            .Include(h => h.TipoHabitante)
            .Include(h => h.DomicilioHabitantes!)
                .ThenInclude(dh => dh.Domicilio!)
                    .ThenInclude(d => d.Bloque!)
            .Where(h => h.Estado == EstadosGlobales.Activo)
            .ToListAsync();

        return View(habitantes);
    }

    // =========================================================
    // DETAILS
    // =========================================================

    public async Task<IActionResult> Details(int? idhabitante)
    {
        if (idhabitante == null)
        {
            return NotFound();
        }

        var habitante = await _context.Habitantes
            .Include(h => h.TipoHabitante)
            .FirstOrDefaultAsync(h =>
                h.IdHabitante == idhabitante &&
                h.Estado == EstadosGlobales.Activo);

        if (habitante == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null)
            {
                return Forbid();
            }

            var pertenece = await _context.DomicilioHabitantes
                .AnyAsync(dh =>
                    dh.IdHabitante == habitante.IdHabitante &&
                    dh.Estado == EstadosGlobales.Activo &&
                    dh.Domicilio != null &&
                    dh.Domicilio.Estado ==
                        EstadosGlobales.Activo &&
                    dh.Domicilio.Bloque != null &&
                    dh.Domicilio.Bloque.Estado ==
                        EstadosGlobales.Activo &&
                    dh.Domicilio.Bloque.IdCondominio ==
                        idCondominio.Value);

            if (!pertenece)
            {
                return Forbid();
            }
        }

        return View(habitante);
    }

    // =========================================================
    // CREATE - GET
    // =========================================================

    public async Task<IActionResult> Create()
    {
        await CargarTiposHabitante();

        return View(new Habitante
        {
            Estado = EstadosGlobales.Activo
        });
    }

    // =========================================================
    // CREATE - POST
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("IdHabitante,Cedula,Nombres,Apellidos,Telefono,Email,EsTitularContrato,IdTipoHabitante")]
        Habitante habitante)
    {
        var tipoHabitante = await _context.TiposHabitante
            .FirstOrDefaultAsync(t =>
                t.IdTipoHabitante ==
                    habitante.IdTipoHabitante &&
                t.Estado == EstadosGlobales.Activo);

        if (tipoHabitante == null)
        {
            ModelState.AddModelError(
                "IdTipoHabitante",
                "Debe seleccionar un tipo de habitante válido."
            );
        }

        if (ModelState.IsValid)
        {
            habitante.Estado =
                EstadosGlobales.Activo;

            _context.Habitantes.Add(habitante);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await CargarTiposHabitante(
            habitante.IdTipoHabitante);

        return View(habitante);
    }

    // =========================================================
    // EDIT - GET
    // =========================================================

    public async Task<IActionResult> Edit(int? idhabitante)
    {
        if (idhabitante == null)
        {
            return NotFound();
        }

        var habitante = await _context.Habitantes
            .FirstOrDefaultAsync(h =>
                h.IdHabitante == idhabitante &&
                h.Estado == EstadosGlobales.Activo);

        if (habitante == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null)
            {
                return Forbid();
            }

            var pertenece = await _context.DomicilioHabitantes
                .AnyAsync(dh =>
                    dh.IdHabitante == habitante.IdHabitante &&
                    dh.Estado == EstadosGlobales.Activo &&
                    dh.Domicilio != null &&
                    dh.Domicilio.Bloque != null &&
                    dh.Domicilio.Bloque.IdCondominio ==
                        idCondominio.Value);

            if (!pertenece)
            {
                return Forbid();
            }
        }

        await CargarTiposHabitante(
            habitante.IdTipoHabitante);

        return View(habitante);
    }

    // =========================================================
    // EDIT - POST
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? idhabitante,
        [Bind("IdHabitante,Cedula,Nombres,Apellidos,Telefono,Email,EsTitularContrato,IdTipoHabitante")]
        Habitante habitante)
    {
        if (idhabitante != habitante.IdHabitante)
        {
            return NotFound();
        }

        var habitanteExistente = await _context.Habitantes
            .FirstOrDefaultAsync(h =>
                h.IdHabitante == idhabitante &&
                h.Estado == EstadosGlobales.Activo);

        if (habitanteExistente == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null)
            {
                return Forbid();
            }

            var pertenece = await _context.DomicilioHabitantes
                .AnyAsync(dh =>
                    dh.IdHabitante ==
                        habitanteExistente.IdHabitante &&
                    dh.Estado == EstadosGlobales.Activo &&
                    dh.Domicilio != null &&
                    dh.Domicilio.Bloque != null &&
                    dh.Domicilio.Bloque.IdCondominio ==
                        idCondominio.Value);

            if (!pertenece)
            {
                return Forbid();
            }
        }

        var tipoHabitante = await _context.TiposHabitante
            .FirstOrDefaultAsync(t =>
                t.IdTipoHabitante ==
                    habitante.IdTipoHabitante &&
                t.Estado == EstadosGlobales.Activo);

        if (tipoHabitante == null)
        {
            ModelState.AddModelError(
                "IdTipoHabitante",
                "Debe seleccionar un tipo de habitante válido."
            );
        }

        if (ModelState.IsValid)
        {
            habitanteExistente.Cedula =
                habitante.Cedula;

            habitanteExistente.Nombres =
                habitante.Nombres;

            habitanteExistente.Apellidos =
                habitante.Apellidos;

            habitanteExistente.Telefono =
                habitante.Telefono;

            habitanteExistente.Email =
                habitante.Email;

            habitanteExistente.EsTitularContrato =
                habitante.EsTitularContrato;

            habitanteExistente.IdTipoHabitante =
                habitante.IdTipoHabitante;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await CargarTiposHabitante(
            habitante.IdTipoHabitante);

        return View(habitante);
    }

    // =========================================================
    // DELETE - GET
    // =========================================================

    public async Task<IActionResult> Delete(int? idhabitante)
    {
        if (idhabitante == null)
        {
            return NotFound();
        }

        var habitante = await _context.Habitantes
            .Include(h => h.TipoHabitante)
            .FirstOrDefaultAsync(h =>
                h.IdHabitante == idhabitante &&
                h.Estado == EstadosGlobales.Activo);

        if (habitante == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null)
            {
                return Forbid();
            }

            var pertenece = await _context.DomicilioHabitantes
                .AnyAsync(dh =>
                    dh.IdHabitante == habitante.IdHabitante &&
                    dh.Estado == EstadosGlobales.Activo &&
                    dh.Domicilio != null &&
                    dh.Domicilio.Bloque != null &&
                    dh.Domicilio.Bloque.IdCondominio ==
                        idCondominio.Value);

            if (!pertenece)
            {
                return Forbid();
            }
        }

        return View(habitante);
    }

    // =========================================================
    // DELETE - POST
    // =========================================================

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int? idhabitante)
    {
        if (idhabitante == null)
        {
            return NotFound();
        }

        var habitante = await _context.Habitantes
            .FirstOrDefaultAsync(h =>
                h.IdHabitante == idhabitante &&
                h.Estado == EstadosGlobales.Activo);

        if (habitante == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null)
            {
                return Forbid();
            }

            var pertenece = await _context.DomicilioHabitantes
                .AnyAsync(dh =>
                    dh.IdHabitante == habitante.IdHabitante &&
                    dh.Estado == EstadosGlobales.Activo &&
                    dh.Domicilio != null &&
                    dh.Domicilio.Bloque != null &&
                    dh.Domicilio.Bloque.IdCondominio ==
                        idCondominio.Value);

            if (!pertenece)
            {
                return Forbid();
            }
        }

        habitante.Estado =
            EstadosGlobales.Inactivo;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // =========================================================
    // AUXILIAR
    // =========================================================

    private async Task CargarTiposHabitante(
        int? idSeleccionado = null)
    {
        var tiposHabitante =
            await _context.TiposHabitante
                .Where(t =>
                    t.Estado == EstadosGlobales.Activo)
                .OrderBy(t => t.Nombre)
                .ToListAsync();

        ViewData["IdTipoHabitante"] =
            new SelectList(
                tiposHabitante,
                "IdTipoHabitante",
                "Nombre",
                idSeleccionado
            );
    }

    private bool HabitanteExists(int? idhabitante)
    {
        return _context.Habitantes
            .Any(h =>
                h.IdHabitante == idhabitante);
    }
}