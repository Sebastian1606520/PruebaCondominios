
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Models;
using PruebaCondominios.Data;

public class FormaPagoController : Controller
{
    private readonly ApplicationDbContext _context;

    public FormaPagoController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: FORMAPAGOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.FormasPago.ToListAsync());
    }

    // GET: FORMAPAGOS/Details/5
    public async Task<IActionResult> Details(int? idformapago)
    {
        if (idformapago == null)
        {
            return NotFound();
        }

        var formapago = await _context.FormasPago
            .FirstOrDefaultAsync(m => m.IdFormaPago == idformapago);
        if (formapago == null)
        {
            return NotFound();
        }

        return View(formapago);
    }

    // GET: FORMAPAGOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: FORMAPAGOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdFormaPago,Nombre,Descripcion,Estado,PagosCuotas")] FormaPago formapago)
    {
        if (ModelState.IsValid)
        {
            _context.Add(formapago);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(formapago);
    }

    // GET: FORMAPAGOS/Edit/5
    public async Task<IActionResult> Edit(int? idformapago)
    {
        if (idformapago == null)
        {
            return NotFound();
        }

        var formapago = await _context.FormasPago.FindAsync(idformapago);
        if (formapago == null)
        {
            return NotFound();
        }
        return View(formapago);
    }

    // POST: FORMAPAGOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idformapago, [Bind("IdFormaPago,Nombre,Descripcion,Estado,PagosCuotas")] FormaPago formapago)
    {
        if (idformapago != formapago.IdFormaPago)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(formapago);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FormaPagoExists(formapago.IdFormaPago))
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
        return View(formapago);
    }

    // GET: FORMAPAGOS/Delete/5
    public async Task<IActionResult> Delete(int? idformapago)
    {
        if (idformapago == null)
        {
            return NotFound();
        }

        var formapago = await _context.FormasPago
            .FirstOrDefaultAsync(m => m.IdFormaPago == idformapago);
        if (formapago == null)
        {
            return NotFound();
        }

        return View(formapago);
    }

    // POST: FORMAPAGOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idformapago)
    {
        var formapago = await _context.FormasPago.FindAsync(idformapago);
        if (formapago != null)
        {
            _context.FormasPago.Remove(formapago);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FormaPagoExists(int? idformapago)
    {
        return _context.FormasPago.Any(e => e.IdFormaPago == idformapago);
    }
}
