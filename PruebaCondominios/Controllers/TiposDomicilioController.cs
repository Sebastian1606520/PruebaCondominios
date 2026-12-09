using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

public class TiposDomicilioController : Controller
{
    private readonly ApplicationDbContext _context;

    public TiposDomicilioController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: TiposDomicilio
    public async Task<IActionResult> Index()
    {
        return View(
            await _context.TiposDomicilio.
            Where(t => t.Estado == EstadosGlobales.Activo).
            ToListAsync()
        );
    }

    // GET: TiposDomicilio/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tipodomicilio = await _context.TiposDomicilio
            .FirstOrDefaultAsync(m => m.IdTipoDomicilio == id);

        if (tipodomicilio == null)
        {
            return NotFound();
        }

        return View(tipodomicilio);
    }

    // GET: TiposDomicilio/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TiposDomicilio/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("IdTipoDomicilio,Nombre,Descripcion,Estado,Domicilios")]
        TipoDomicilio tipodomicilio)
    {
        if (ModelState.IsValid)
        {   
          
            _context.Add(tipodomicilio);
            tipodomicilio.Estado = EstadosGlobales.Activo;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(tipodomicilio);
    }

    // GET: TiposDomicilio/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tipodomicilio = await _context.TiposDomicilio
            .FindAsync(id);

        if (tipodomicilio == null)
        {
            return NotFound();
        }

        return View(tipodomicilio);
    }

    // POST: TiposDomicilio/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("IdTipoDomicilio,Nombre,Descripcion,Estado,Domicilios")]
        TipoDomicilio tipodomicilio)
    {
        if (id != tipodomicilio.IdTipoDomicilio)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tipodomicilio);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoDomicilioExists(tipodomicilio.IdTipoDomicilio))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(tipodomicilio);
    }

    // GET: TiposDomicilio/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tipodomicilio = await _context.TiposDomicilio
            .FirstOrDefaultAsync(m => m.IdTipoDomicilio == id);

        if (tipodomicilio == null)
        {
            return NotFound();
        }

        return View(tipodomicilio);
    }

    // POST: TiposDomicilio/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tipodomicilio = await _context.TiposDomicilio
            .FindAsync(id);

        if (tipodomicilio == null)
        {
            return NotFound();
        }

        tipodomicilio.Estado = EstadosGlobales.Inactivo;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // Verificar si existe un Tipo de Domicilio
    private bool TipoDomicilioExists(int id)
    {
        return _context.TiposDomicilio
            .Any(e => e.IdTipoDomicilio == id);
    }
}