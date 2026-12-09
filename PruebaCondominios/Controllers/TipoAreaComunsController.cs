using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Models;
using PruebaCondominios.Data;

namespace PruebaCondominios.Controllers
{
    public class TipoAreaComunsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TipoAreaComunsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TipoAreaComuns
        public async Task<IActionResult> Index()
        {
            var tipos = await _context.TiposAreaComun
                .Include(t => t.AreasComunes)
                .ToListAsync();

            return View(tipos);
        }

        // GET: TipoAreaComuns/Details/5
        public async Task<IActionResult> Details(int? idtipoareacomun)
        {
            if (idtipoareacomun == null)
            {
                return NotFound();
            }

            var tipoareacomun = await _context.TiposAreaComun
                .Include(t => t.AreasComunes)
                .FirstOrDefaultAsync(m => m.IdTipoAreaComun == idtipoareacomun);

            if (tipoareacomun == null)
            {
                return NotFound();
            }

            return View(tipoareacomun);
        }

        // GET: TipoAreaComuns/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TipoAreaComuns/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Descripcion")] TipoAreaComun tipoareacomun)
        {
            if (ModelState.IsValid)
            {
                tipoareacomun.Estado = "ACT";
                _context.Add(tipoareacomun);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(tipoareacomun);
        }

        // GET: TipoAreaComuns/Edit/5
        public async Task<IActionResult> Edit(int? idtipoareacomun)
        {
            if (idtipoareacomun == null)
            {
                return NotFound();
            }

            var tipoareacomun = await _context.TiposAreaComun.FindAsync(idtipoareacomun);
            if (tipoareacomun == null)
            {
                return NotFound();
            }

            return View(tipoareacomun);
        }

        // POST: TipoAreaComuns/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? idtipoareacomun, [Bind("IdTipoAreaComun,Nombre,Descripcion")] TipoAreaComun tipoareacomun)
        {
            if (idtipoareacomun != null && idtipoareacomun != tipoareacomun.IdTipoAreaComun)
            {
                return NotFound();
            }

            var existente = await _context.TiposAreaComun.FindAsync(tipoareacomun.IdTipoAreaComun);
            if (existente == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    existente.Nombre = tipoareacomun.Nombre;
                    existente.Descripcion = tipoareacomun.Descripcion;

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipoAreaComunExists(tipoareacomun.IdTipoAreaComun))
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

            tipoareacomun.Estado = existente.Estado;
            return View(tipoareacomun);
        }

        // GET: TipoAreaComuns/Delete/5
        public async Task<IActionResult> Delete(int? idtipoareacomun)
        {
            if (idtipoareacomun == null)
            {
                return NotFound();
            }

            var tipoareacomun = await _context.TiposAreaComun
                .Include(t => t.AreasComunes)
                .FirstOrDefaultAsync(m => m.IdTipoAreaComun == idtipoareacomun);

            if (tipoareacomun == null)
            {
                return NotFound();
            }

            return View(tipoareacomun);
        }

        // POST: TipoAreaComuns/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? idtipoareacomun)
        {
            if (idtipoareacomun == null)
            {
                return NotFound();
            }

            var tipoareacomun = await _context.TiposAreaComun.FindAsync(idtipoareacomun);
            if (tipoareacomun != null)
            {
                _context.TiposAreaComun.Remove(tipoareacomun);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TipoAreaComunExists(int idtipoareacomun)
        {
            return _context.TiposAreaComun.Any(e => e.IdTipoAreaComun == idtipoareacomun);
        }
    }
}