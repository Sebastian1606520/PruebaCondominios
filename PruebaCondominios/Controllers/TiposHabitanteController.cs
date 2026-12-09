using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Models;
using PruebaCondominios.Data;
using PruebaCondominios.Common.Constants;

public class TiposHabitanteController : Controller
{
    private readonly ApplicationDbContext _context;

    public TiposHabitanteController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: TIPOSHABITANTE
    public async Task<IActionResult> Index()
    {
        // Mostrar únicamente los tipos de habitante activos
        var tiposHabitante = await _context.TiposHabitante
            .Where(t => t.Estado == EstadosGlobales.Activo)
            .ToListAsync();

        return View(tiposHabitante);
    }

    // GET: TIPOSHABITANTE/Details/5
    public async Task<IActionResult> Details(int? idtipohabitante)
    {
        if (idtipohabitante == null)
        {
            return NotFound();
        }

        var tipohabitante = await _context.TiposHabitante
            .FirstOrDefaultAsync(t =>
                t.IdTipoHabitante == idtipohabitante);

        if (tipohabitante == null)
        {
            return NotFound();
        }

        return View(tipohabitante);
    }

    // GET: TIPOSHABITANTE/Create
    public IActionResult Create()
    {
        var tipohabitante = new TipoHabitante
        {
            Estado = EstadosGlobales.Activo
        };

        return View(tipohabitante);
    }

    // POST: TIPOSHABITANTE/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("IdTipoHabitante,Nombre")]
        TipoHabitante tipohabitante)
    {
        if (ModelState.IsValid)
        {
            // Todo nuevo tipo de habitante comienza activo
            tipohabitante.Estado = EstadosGlobales.Activo;

            _context.TiposHabitante.Add(tipohabitante);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(tipohabitante);
    }

    // GET: TIPOSHABITANTE/Edit/5
    public async Task<IActionResult> Edit(int? idtipohabitante)
    {
        if (idtipohabitante == null)
        {
            return NotFound();
        }

        var tipohabitante = await _context.TiposHabitante
            .FindAsync(idtipohabitante);

        if (tipohabitante == null)
        {
            return NotFound();
        }

        return View(tipohabitante);
    }

    // POST: TIPOSHABITANTE/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? idtipohabitante,
        [Bind("IdTipoHabitante,Nombre")]
        TipoHabitante tipohabitante)
    {
        if (idtipohabitante != tipohabitante.IdTipoHabitante)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var tipoExistente =
                    await _context.TiposHabitante
                        .FindAsync(idtipohabitante);

                if (tipoExistente == null)
                {
                    return NotFound();
                }

                // Actualizamos únicamente los datos editables
                tipoExistente.Nombre = tipohabitante.Nombre;

                // NO modificamos Estado
                // Si estaba ACT, continúa ACT.

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoHabitanteExists(
                    tipohabitante.IdTipoHabitante))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(tipohabitante);
    }

    // GET: TIPOSHABITANTE/Delete/5
    public async Task<IActionResult> Delete(int? idtipohabitante)
    {
        if (idtipohabitante == null)
        {
            return NotFound();
        }

        var tipohabitante = await _context.TiposHabitante
            .FirstOrDefaultAsync(t =>
                t.IdTipoHabitante == idtipohabitante);

        if (tipohabitante == null)
        {
            return NotFound();
        }

        return View(tipohabitante);
    }

    // POST: TIPOSHABITANTE/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int? idtipohabitante)
    {
        if (idtipohabitante == null)
        {
            return NotFound();
        }

        var tipohabitante = await _context.TiposHabitante
            .FindAsync(idtipohabitante);

        if (tipohabitante == null)
        {
            return NotFound();
        }

        // Borrado lógico:
        // NO eliminamos el registro de la base de datos.
        tipohabitante.Estado = EstadosGlobales.Inactivo;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool TipoHabitanteExists(int? idtipohabitante)
    {
        return _context.TiposHabitante
            .Any(e => e.IdTipoHabitante == idtipohabitante);
    }
}