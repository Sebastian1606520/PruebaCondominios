using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

public class BancoController : Controller
{
    private readonly ApplicationDbContext _context;

    public BancoController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: BANCOS
    public async Task<IActionResult> Index()
    {
        return View(await _context.Bancos.ToListAsync());
    }

    // GET: BANCOS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var banco = await _context.Bancos
            .FirstOrDefaultAsync(m => m.IdBanco == id);

        if (banco == null)
        {
            return NotFound();
        }

        return View(banco);
    }

    // GET: BANCOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: BANCOS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdBanco,Nombre,Codigo,Estado")] Banco banco)
    {
        ModelState.Remove(nameof(banco.CuentasBancarias));

        if (ModelState.IsValid)
        {
            _context.Add(banco);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(banco);
    }

    // GET: BANCOS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var banco = await _context.Bancos.FindAsync(id);
        if (banco == null)
        {
            return NotFound();
        }
        return View(banco);
    }

    // POST: BANCOS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("IdBanco,Nombre,Codigo,Estado")] Banco banco)
    {
        if (id != banco.IdBanco)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(banco);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BancoExists(banco.IdBanco))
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
        return View(banco);
    }

    // GET: BANCOS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var banco = await _context.Bancos
            .FirstOrDefaultAsync(m => m.IdBanco == id);

        if (banco == null)
        {
            return NotFound();
        }

        return View(banco);
    }

    // POST: BANCOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var banco = await _context.Bancos.FindAsync(id);
        if (banco != null)
        {
            _context.Bancos.Remove(banco);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool BancoExists(int id)
    {
        return _context.Bancos.Any(e => e.IdBanco == id);
    }
}