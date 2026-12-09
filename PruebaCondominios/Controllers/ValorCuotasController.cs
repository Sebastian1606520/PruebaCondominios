using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Data;
using PruebaCondominios.Models;
using PruebaCondominios.Common.Constants;

public class ValorCuotasController : Controller
{
    private readonly ApplicationDbContext _context;

    public ValorCuotasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: VALORCUOTAS
    public async Task<IActionResult> Index()
    {
        var valoresCuota = await _context.ValoresCuota
            .Include(v => v.Condominio)
            .AsNoTracking()
            .ToListAsync();

        return View(valoresCuota);
    }

    // GET: VALORCUOTAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var valorcuota = await _context.ValoresCuota
            .Include(v => v.Condominio)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdValorCuota == id);

        if (valorcuota == null) return NotFound();

        return View(valorcuota);
    }

    // GET: VALORCUOTAS/Create
    public async Task<IActionResult> Create()
    {
        await CargarCondominiosAsync();
        return View();
    }

    // POST: VALORCUOTAS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdValorCuota,IdCondominio,Valor,FechaInicio,FechaFin,Descripcion,Estado")] ValorCuota valorcuota)
    {
        ModelState.Remove(nameof(valorcuota.Condominio));
        ModelState.Remove(nameof(valorcuota.Cuotas));

        if (valorcuota.FechaInicio == DateTime.MinValue)
        {
            valorcuota.FechaInicio = DateTime.Today;
        }

        valorcuota.Estado = EstadosGlobales.Activo;

        if (ModelState.IsValid)
        {
            _context.Add(valorcuota);
            await _context.SaveChangesAsync();
            TempData["Success"] = "La tarifa fue registrada correctamente en el catálogo.";
            return RedirectToAction(nameof(Index));
        }

        await CargarCondominiosAsync(valorcuota.IdCondominio);
        return View(valorcuota);
    }

    // GET: VALORCUOTAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var valorcuota = await _context.ValoresCuota.FindAsync(id);
        if (valorcuota == null) return NotFound();

        await CargarCondominiosAsync(valorcuota.IdCondominio);
        return View(valorcuota);
    }

    // POST: VALORCUOTAS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("IdValorCuota,IdCondominio,Valor,FechaInicio,FechaFin,Descripcion,Estado")] ValorCuota valorcuota)
    {
        if (id != valorcuota.IdValorCuota) return NotFound();

        ModelState.Remove(nameof(valorcuota.Condominio));
        ModelState.Remove(nameof(valorcuota.Cuotas));

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(valorcuota);
                await _context.SaveChangesAsync();
                TempData["Success"] = "La tarifa se actualizó exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ValorCuotaExists(valorcuota.IdValorCuota))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }

        await CargarCondominiosAsync(valorcuota.IdCondominio);
        return View(valorcuota);
    }

    // GET: VALORCUOTAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var valorcuota = await _context.ValoresCuota
            .Include(v => v.Condominio)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdValorCuota == id);

        if (valorcuota == null) return NotFound();

        return View(valorcuota);
    }

    // POST: VALORCUOTAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var valorcuota = await _context.ValoresCuota.FindAsync(id);
        if (valorcuota != null)
        {
            _context.ValoresCuota.Remove(valorcuota);
            await _context.SaveChangesAsync();
            TempData["Success"] = "La tarifa fue eliminada del catálogo.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool ValorCuotaExists(int id)
    {
        return _context.ValoresCuota.Any(e => e.IdValorCuota == id);
    }

    private async Task CargarCondominiosAsync(int? idCondominioSeleccionado = null)
    {
        var condominios = await _context.Condominios
            .Where(c => c.Estado == EstadosGlobales.Activo)
            .AsNoTracking()
            .ToListAsync();

        ViewData["IdCondominio"] = new SelectList(condominios, "IdCondominio", "Nombre", idCondominioSeleccionado);
    }
}