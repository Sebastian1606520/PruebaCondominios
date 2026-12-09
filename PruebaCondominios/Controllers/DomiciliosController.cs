using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Common.Extensions;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

public class DomiciliosController : Controller
{
    private readonly ApplicationDbContext _context;

    public DomiciliosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // =========================================================
    // INDEX
    // =========================================================

    public async Task<IActionResult> Index()
    {
        var domicilios = _context.Domicilios
            .Where(d => d.Estado == EstadosGlobales.Activo)
            .Include(d => d.Bloque)
                .ThenInclude(b => b.Condominio)
            .Include(d => d.TipoDomicilio)
            .Include(d => d.DomicilioHabitantes)
                .ThenInclude(dh => dh.Habitante)
            .AsQueryable();

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null)
            {
                return Forbid();
            }

            domicilios = domicilios.Where(d =>
                d.Bloque != null &&
                d.Bloque.IdCondominio == idCondominio.Value);
        }

        return View(await domicilios.AsNoTracking().ToListAsync());
    }

    // =========================================================
    // DETAILS
    // =========================================================

    public async Task<IActionResult> Details(int? iddomicilio)
    {
        if (iddomicilio == null)
        {
            return NotFound();
        }

        var domicilio = await _context.Domicilios
            .Include(d => d.Bloque)
                .ThenInclude(b => b.Condominio)
            .Include(d => d.TipoDomicilio)
            .Include(d => d.DomicilioHabitantes)
                .ThenInclude(dh => dh.Habitante)
                    .ThenInclude(h => h.TipoHabitante)
            .FirstOrDefaultAsync(d =>
                d.IdDomicilio == iddomicilio &&
                d.Estado == EstadosGlobales.Activo);

        if (domicilio == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                domicilio.Bloque == null ||
                domicilio.Bloque.IdCondominio != idCondominio.Value)
            {
                return Forbid();
            }
        }

        var habitantesActivos = domicilio.DomicilioHabitantes?
            .Where(dh => dh.Estado == EstadosGlobales.Activo && dh.Habitante != null)
            .ToList() ?? new List<DomicilioHabitantes>();

        ViewBag.EstaOcupado = habitantesActivos.Any();
        ViewBag.HabitantesActivos = habitantesActivos;

        return View(domicilio);
    }

    // =========================================================
    // CREATE - GET
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CargarListas();

        var domicilio = new Domicilios
        {
            Estado = EstadosGlobales.Activo
        };

        return View(domicilio);
    }

    // =========================================================
    // CREATE - POST
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Numero,Piso,Descripcion,IdTipoDomicilio,IdBloque")]
        Domicilios domicilio)
    {
        ModelState.Remove(nameof(domicilio.Bloque));
        ModelState.Remove(nameof(domicilio.TipoDomicilio));
        ModelState.Remove(nameof(domicilio.DomicilioHabitantes));
        ModelState.Remove(nameof(domicilio.Cuotas));

        var bloque = await _context.Bloques
            .FirstOrDefaultAsync(b =>
                b.IdBloque == domicilio.IdBloque &&
                b.Estado == EstadosGlobales.Activo);

        if (bloque == null)
        {
            ModelState.AddModelError(
                "IdBloque",
                "Debe seleccionar un bloque válido."
            );
        }
        else if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                bloque.IdCondominio != idCondominio.Value)
            {
                return Forbid();
            }
        }

        var tipoDomicilio = await _context.TiposDomicilio
            .FirstOrDefaultAsync(t =>
                t.IdTipoDomicilio == domicilio.IdTipoDomicilio &&
                t.Estado == EstadosGlobales.Activo);

        if (tipoDomicilio == null)
        {
            ModelState.AddModelError(
                "IdTipoDomicilio",
                "Debe seleccionar un tipo de domicilio válido."
            );
        }

        if (ModelState.IsValid)
        {
            domicilio.Estado = EstadosGlobales.Activo;
            _context.Domicilios.Add(domicilio);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await CargarListas(
            domicilio.IdBloque,
            domicilio.IdTipoDomicilio
        );

        return View(domicilio);
    }

    // =========================================================
    // EDIT - GET
    // =========================================================

    public async Task<IActionResult> Edit(int? iddomicilio)
    {
        if (iddomicilio == null)
        {
            return NotFound();
        }

        var domicilio = await _context.Domicilios
            .Include(d => d.Bloque)
            .Include(d => d.TipoDomicilio)
            .Include(d => d.DomicilioHabitantes)
            .FirstOrDefaultAsync(d =>
                d.IdDomicilio == iddomicilio &&
                d.Estado == EstadosGlobales.Activo);

        if (domicilio == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                domicilio.Bloque == null ||
                domicilio.Bloque.IdCondominio != idCondominio.Value)
            {
                return Forbid();
            }
        }

        var habitanteActual = domicilio.DomicilioHabitantes?
            .FirstOrDefault(dh => dh.Estado == EstadosGlobales.Activo);

        await CargarListas(
            domicilio.IdBloque,
            domicilio.IdTipoDomicilio,
            habitanteActual?.IdHabitante
        );

        return View(domicilio);
    }

    // =========================================================
    // EDIT - POST
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? iddomicilio,
        [Bind("IdDomicilio,Numero,Piso,Descripcion,IdTipoDomicilio,IdBloque")]
        Domicilios domicilio,
        int? idHabitanteSeleccionado,
        int? idHabitanteAdicional)
    {
        if (iddomicilio != domicilio.IdDomicilio)
        {
            return NotFound();
        }

        ModelState.Remove(nameof(domicilio.Bloque));
        ModelState.Remove(nameof(domicilio.TipoDomicilio));
        ModelState.Remove(nameof(domicilio.DomicilioHabitantes));
        ModelState.Remove(nameof(domicilio.Cuotas));

        var domicilioExistente = await _context.Domicilios
            .Include(d => d.Bloque)
            .Include(d => d.DomicilioHabitantes)
            .FirstOrDefaultAsync(d =>
                d.IdDomicilio == iddomicilio &&
                d.Estado == EstadosGlobales.Activo);

        if (domicilioExistente == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                domicilioExistente.Bloque == null ||
                domicilioExistente.Bloque.IdCondominio != idCondominio.Value)
            {
                return Forbid();
            }
        }

        var bloqueNuevo = await _context.Bloques
            .FirstOrDefaultAsync(b =>
                b.IdBloque == domicilio.IdBloque &&
                b.Estado == EstadosGlobales.Activo);

        if (bloqueNuevo == null)
        {
            ModelState.AddModelError(
                "IdBloque",
                "Debe seleccionar un bloque válido."
            );
        }
        else if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                bloqueNuevo.IdCondominio != idCondominio.Value)
            {
                return Forbid();
            }
        }

        var tipoDomicilio = await _context.TiposDomicilio
            .FirstOrDefaultAsync(t =>
                t.IdTipoDomicilio == domicilio.IdTipoDomicilio &&
                t.Estado == EstadosGlobales.Activo);

        if (tipoDomicilio == null)
        {
            ModelState.AddModelError(
                "IdTipoDomicilio",
                "Debe seleccionar un tipo de domicilio válido."
            );
        }

        bool yaTieneOcupacionActiva = domicilioExistente.DomicilioHabitantes?
            .Any(dh => dh.Estado == EstadosGlobales.Activo) == true;

        bool ocuparaConPrincipal = idHabitanteSeleccionado.HasValue && idHabitanteSeleccionado.Value > 0;

        if (idHabitanteAdicional.HasValue && idHabitanteAdicional.Value > 0
            && !yaTieneOcupacionActiva && !ocuparaConPrincipal)
        {
            ModelState.AddModelError(
                string.Empty,
                "Solo puede asignar un habitante adicional si el domicilio tiene un residente principal u ocupación activa."
            );
        }

        if (ModelState.IsValid)
        {
            domicilioExistente.Numero = domicilio.Numero;
            domicilioExistente.Piso = domicilio.Piso;
            domicilioExistente.Descripcion = domicilio.Descripcion;
            domicilioExistente.IdTipoDomicilio = domicilio.IdTipoDomicilio;
            domicilioExistente.IdBloque = domicilio.IdBloque;

            var relacionActual = domicilioExistente.DomicilioHabitantes?
                .FirstOrDefault(dh => dh.Estado == EstadosGlobales.Activo);

            if (ocuparaConPrincipal)
            {
                if (relacionActual == null || relacionActual.IdHabitante != idHabitanteSeleccionado!.Value)
                {
                    if (relacionActual != null)
                    {
                        relacionActual.Estado = EstadosGlobales.Inactivo;
                    }

                    _context.DomicilioHabitantes.Add(new DomicilioHabitantes
                    {
                        IdDomicilio = domicilio.IdDomicilio,
                        IdHabitante = idHabitanteSeleccionado!.Value,
                        Estado = EstadosGlobales.Activo
                    });
                }
            }
            else if (relacionActual != null)
            {
                relacionActual.Estado = EstadosGlobales.Inactivo;
            }

            if (idHabitanteAdicional.HasValue && idHabitanteAdicional.Value > 0)
            {
                bool yaVinculado = domicilioExistente.DomicilioHabitantes?
                    .Any(dh => dh.IdHabitante == idHabitanteAdicional.Value && dh.Estado == EstadosGlobales.Activo) == true;

                if (!yaVinculado)
                {
                    _context.DomicilioHabitantes.Add(new DomicilioHabitantes
                    {
                        IdDomicilio = domicilio.IdDomicilio,
                        IdHabitante = idHabitanteAdicional.Value,
                        Estado = EstadosGlobales.Activo
                    });
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await CargarListas(
            domicilio.IdBloque,
            domicilio.IdTipoDomicilio,
            idHabitanteSeleccionado
        );

        return View(domicilio);
    }

    // =========================================================
    // DELETE - GET
    // =========================================================

    public async Task<IActionResult> Delete(int? iddomicilio)
    {
        if (iddomicilio == null)
        {
            return NotFound();
        }

        var domicilio = await _context.Domicilios
            .Include(d => d.Bloque)
            .Include(d => d.TipoDomicilio)
            .Include(d => d.DomicilioHabitantes)
                .ThenInclude(dh => dh.Habitante)
            .FirstOrDefaultAsync(d =>
                d.IdDomicilio == iddomicilio &&
                d.Estado == EstadosGlobales.Activo);

        if (domicilio == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                domicilio.Bloque == null ||
                domicilio.Bloque.IdCondominio != idCondominio.Value)
            {
                return Forbid();
            }
        }

        return View(domicilio);
    }

    // =========================================================
    // DELETE - POST
    // =========================================================

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? iddomicilio)
    {
        if (iddomicilio == null)
        {
            return NotFound();
        }

        var domicilio = await _context.Domicilios
            .Include(d => d.Bloque)
            .Include(d => d.DomicilioHabitantes)
            .FirstOrDefaultAsync(d =>
                d.IdDomicilio == iddomicilio &&
                d.Estado == EstadosGlobales.Activo);

        if (domicilio == null)
        {
            return NotFound();
        }

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio == null ||
                domicilio.Bloque == null ||
                domicilio.Bloque.IdCondominio != idCondominio.Value)
            {
                return Forbid();
            }
        }

        domicilio.Estado = EstadosGlobales.Inactivo;

        if (domicilio.DomicilioHabitantes != null)
        {
            foreach (var dh in domicilio.DomicilioHabitantes.Where(dh => dh.Estado == EstadosGlobales.Activo))
            {
                dh.Estado = EstadosGlobales.Inactivo;
            }
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // =========================================================
    // AUXILIAR
    // =========================================================

    private async Task CargarListas(
        int? idBloqueSeleccionado = null,
        int? idTipoSeleccionado = null,
        int? idHabitanteSeleccionado = null)
    {
        var bloques = _context.Bloques
            .Where(b => b.Estado == EstadosGlobales.Activo);

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();

            if (idCondominio != null)
            {
                bloques = bloques.Where(b =>
                    b.IdCondominio == idCondominio.Value);
            }
        }

        var listaBloques = await bloques
            .OrderBy(b => b.Nombre)
            .ToListAsync();

        var tiposDomicilio = await _context.TiposDomicilio
            .Where(t => t.Estado == EstadosGlobales.Activo)
            .OrderBy(t => t.Nombre)
            .ToListAsync();

        var habitantesRaw = await _context.Habitantes
            .Include(h => h.TipoHabitante)
            .Where(h => h.Estado == EstadosGlobales.Activo)
            .OrderBy(h => h.Apellidos)
            .ThenBy(h => h.Nombres)
            .AsNoTracking()
            .ToListAsync();

        var habitantes = habitantesRaw
            .Select(h => new
            {
                h.IdHabitante,
                NombreCompleto = $"{h.Nombres} {h.Apellidos} (CI: {h.Cedula})"
            })
            .ToList();

        ViewBag.Bloques = new SelectList(
            listaBloques,
            "IdBloque",
            "Nombre",
            idBloqueSeleccionado
        );

        ViewBag.TiposDomicilio = new SelectList(
            tiposDomicilio,
            "IdTipoDomicilio",
            "Nombre",
            idTipoSeleccionado
        );

        ViewBag.Habitantes = new SelectList(
            habitantes,
            "IdHabitante",
            "NombreCompleto",
            idHabitanteSeleccionado
        );

        ViewBag.HabitantesAdicionales = new SelectList(
            habitantes,
            "IdHabitante",
            "NombreCompleto"
        );
    }

    private bool DomicilioExists(int? iddomicilio)
    {
        return _context.Domicilios
            .Any(e => e.IdDomicilio == iddomicilio);
    }
}