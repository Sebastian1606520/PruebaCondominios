using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Common.Extensions;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

public class AreaComunsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AreaComunsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: AreaComuns
    public async Task<IActionResult> Index()
    {
        var areasComunes = _context.AreasComunes
            .Include(a => a.Condominio)
            .Include(a => a.TipoAreaComun)
            .Where(a => a.Estado == EstadosGlobales.Activo)
            .AsQueryable();

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();
            if (idCondominio == null) return Forbid();

            areasComunes = areasComunes.Where(a => a.IdCondominio == idCondominio.Value);
        }

        return View(await areasComunes.AsNoTracking().ToListAsync());
    }

    // GET: AreaComuns/Details/5
    public async Task<IActionResult> Details(int? idareacomun)
    {
        if (idareacomun == null) return NotFound();

        var areacomun = await _context.AreasComunes
            .Include(a => a.Condominio)
            .Include(a => a.TipoAreaComun)
            .FirstOrDefaultAsync(a => a.IdAreaComun == idareacomun && a.Estado == EstadosGlobales.Activo);

        if (areacomun == null) return NotFound();

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();
            if (idCondominio == null || areacomun.IdCondominio != idCondominio.Value) return Forbid();
        }

        return View(areacomun);
    }

    // GET: AreaComuns/Create
    public async Task<IActionResult> Create()
    {
        await CargarListasAsync();
        return View();
    }

    // POST: AreaComuns/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdCondominio,IdTipoAreaComun,Nombre,Descripcion,Tamaño,PrecioHora")] AreaComun areacomun)
    {
        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();
            if (idCondominio == null) return Forbid();
            areacomun.IdCondominio = idCondominio.Value;
        }

        ModelState.Remove(nameof(areacomun.Condominio));
        ModelState.Remove(nameof(areacomun.TipoAreaComun));
        ModelState.Remove(nameof(areacomun.Estado));

        if (ModelState.IsValid)
        {
            areacomun.Estado = EstadosGlobales.Activo;
            _context.AreasComunes.Add(areacomun);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Área común registrada exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        await CargarListasAsync(areacomun.IdCondominio, areacomun.IdTipoAreaComun);
        return View(areacomun);
    }

    // GET: AreaComuns/Edit/5
    public async Task<IActionResult> Edit(int? idareacomun)
    {
        if (idareacomun == null) return NotFound();

        var areacomun = await _context.AreasComunes.FirstOrDefaultAsync(a => a.IdAreaComun == idareacomun && a.Estado == EstadosGlobales.Activo);
        if (areacomun == null) return NotFound();

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();
            if (idCondominio == null || areacomun.IdCondominio != idCondominio.Value) return Forbid();
        }

        await CargarListasAsync(areacomun.IdCondominio, areacomun.IdTipoAreaComun);
        return View(areacomun);
    }

    // POST: AreaComuns/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int idareacomun, [Bind("IdAreaComun,IdCondominio,IdTipoAreaComun,Nombre,Descripcion,Tamaño,PrecioHora")] AreaComun areacomun)
    {
        if (idareacomun != areacomun.IdAreaComun) return NotFound();

        var areaExistente = await _context.AreasComunes.FirstOrDefaultAsync(a => a.IdAreaComun == idareacomun && a.Estado == EstadosGlobales.Activo);
        if (areaExistente == null) return NotFound();

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();
            if (idCondominio == null || areaExistente.IdCondominio != idCondominio.Value) return Forbid();
            areacomun.IdCondominio = idCondominio.Value;
        }

        ModelState.Remove(nameof(areacomun.Condominio));
        ModelState.Remove(nameof(areacomun.TipoAreaComun));
        ModelState.Remove(nameof(areacomun.Estado));

        if (ModelState.IsValid)
        {
            areaExistente.IdCondominio = areacomun.IdCondominio;
            areaExistente.IdTipoAreaComun = areacomun.IdTipoAreaComun;
            areaExistente.Nombre = areacomun.Nombre;
            areaExistente.Descripcion = areacomun.Descripcion;
            areaExistente.Tamaño = areacomun.Tamaño;
            areaExistente.PrecioHora = areacomun.PrecioHora;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Área común actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        await CargarListasAsync(areacomun.IdCondominio, areacomun.IdTipoAreaComun);
        return View(areacomun);
    }

    // GET: AreaComuns/Delete/5
    public async Task<IActionResult> Delete(int? idareacomun)
    {
        if (idareacomun == null) return NotFound();

        var areacomun = await _context.AreasComunes
            .Include(a => a.Condominio)
            .Include(a => a.TipoAreaComun)
            .FirstOrDefaultAsync(a => a.IdAreaComun == idareacomun && a.Estado == EstadosGlobales.Activo);

        if (areacomun == null) return NotFound();

        if (!User.TieneAccesoGlobal())
        {
            var idCondominio = User.ObtenerIdCondominio();
            if (idCondominio == null || areacomun.IdCondominio != idCondominio.Value) return Forbid();
        }

        return View(areacomun);
    }

    // POST: AreaComuns/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int idareacomun)
    {
        var areacomun = await _context.AreasComunes.FirstOrDefaultAsync(a => a.IdAreaComun == idareacomun && a.Estado == EstadosGlobales.Activo);
        if (areacomun != null)
        {
            if (!User.TieneAccesoGlobal())
            {
                var idCondominio = User.ObtenerIdCondominio();
                if (idCondominio == null || areacomun.IdCondominio != idCondominio.Value) return Forbid();
            }

            areacomun.Estado = EstadosGlobales.Inactivo;
            await _context.SaveChangesAsync();
            TempData["Success"] = "El área común fue desactivada del catálogo.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarListasAsync(int? idCondominioSeleccionado = null, int? idTipoSeleccionado = null)
    {
        if (User.TieneAccesoGlobal())
        {
            var condominios = await _context.Condominios.Where(c => c.Estado == EstadosGlobales.Activo).OrderBy(c => c.Nombre).ToListAsync();
            ViewData["IdCondominio"] = new SelectList(condominios, "IdCondominio", "Nombre", idCondominioSeleccionado);
        }
        else
        {
            var idCondominio = User.ObtenerIdCondominio();
            var condominio = await _context.Condominios.FirstOrDefaultAsync(c => c.IdCondominio == idCondominio);
            ViewBag.IdCondominio = idCondominio;
            ViewBag.NombreCondominio = condominio?.Nombre;
        }

        var tipos = await _context.TiposAreaComun.Where(t => t.Estado == EstadosGlobales.Activo).OrderBy(t => t.Nombre).ToListAsync();
        ViewData["IdTipoAreaComun"] = new SelectList(tipos, "IdTipoAreaComun", "Nombre", idTipoSeleccionado);
    }
}