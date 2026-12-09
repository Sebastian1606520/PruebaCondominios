using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

public class CuentaBancariasController : Controller
{
    private readonly ApplicationDbContext _context;

    public CuentaBancariasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CUENTABANCARIAS
    public async Task<IActionResult> Index()
    {
        // Se cargan Banco y Condominio para mostrarlos en la tabla
        var cuentas = await _context.CuentasBancarias
            .Include(c => c.Banco)
            .Include(c => c.Condominio)
            .ToListAsync();

        return View(cuentas);
    }

    // GET: CUENTABANCARIAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cuentabancaria = await _context.CuentasBancarias
            .Include(c => c.Banco)
            .Include(c => c.Condominio)
            .FirstOrDefaultAsync(m => m.IdCuentaBancaria == id);

        if (cuentabancaria == null)
        {
            return NotFound();
        }

        return View(cuentabancaria);
    }

    // GET: CUENTABANCARIAS/Create
    public IActionResult Create()
    {
        CargarListasDesplegables();
        return View();
    }

    // POST: CUENTABANCARIAS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdCuentaBancaria,IdCondominio,IdBanco,NumeroCuenta,TipoCuenta,TitularCuenta,SaldoInicial,Estado")] CuentaBancaria cuentaBancaria)
    {
        if (ModelState.IsValid)
        {
            _context.Add(cuentaBancaria);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Si hay error de validación, recargar selectores
        ViewData["IdCondominio"] = new SelectList(_context.Condominios, "IdCondominio", "Nombre", cuentaBancaria.IdCondominio);
        ViewData["IdBanco"] = new SelectList(_context.Bancos, "IdBanco", "Nombre", cuentaBancaria.IdBanco);
        return View(cuentaBancaria);
    }

    // GET: CUENTABANCARIAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cuentabancaria = await _context.CuentasBancarias.FindAsync(id);
        if (cuentabancaria == null)
        {
            return NotFound();
        }

        CargarListasDesplegables(cuentabancaria.IdCondominio, cuentabancaria.IdBanco);
        return View(cuentabancaria);
    }

    // POST: CUENTABANCARIAS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("IdCuentaBancaria,IdCondominio,IdBanco,NumeroCuenta,TipoCuenta,TitularCuenta,SaldoInicial,Estado")] CuentaBancaria cuentabancaria)
    {
        if (id != cuentabancaria.IdCuentaBancaria)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(cuentabancaria);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CuentaBancariaExists(cuentabancaria.IdCuentaBancaria))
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

        CargarListasDesplegables(cuentabancaria.IdCondominio, cuentabancaria.IdBanco);
        return View(cuentabancaria);
    }

    // GET: CUENTABANCARIAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cuentabancaria = await _context.CuentasBancarias
            .Include(c => c.Banco)
            .Include(c => c.Condominio)
            .FirstOrDefaultAsync(m => m.IdCuentaBancaria == id);

        if (cuentabancaria == null)
        {
            return NotFound();
        }

        return View(cuentabancaria);
    }

    // POST: CUENTABANCARIAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cuentabancaria = await _context.CuentasBancarias.FindAsync(id);
        if (cuentabancaria != null)
        {
            _context.CuentasBancarias.Remove(cuentabancaria);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool CuentaBancariaExists(int id)
    {
        return _context.CuentasBancarias.Any(e => e.IdCuentaBancaria == id);
    }

    private void CargarListasDesplegables(int? idCondominio = null, int? idBanco = null)
    {
        ViewData["IdCondominio"] = new SelectList(_context.Condominios.Where(c => c.Estado == "ACT"), "IdCondominio", "Nombre", idCondominio);
        ViewData["IdBanco"] = new SelectList(_context.Bancos.Where(b => b.Estado == "ACT"), "IdBanco", "Nombre", idBanco);
    }
}