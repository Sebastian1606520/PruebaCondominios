using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

public class ArriendoAreaComunsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ArriendoAreaComunsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // =========================================================
    // INDEX - Carga optimizada con Includes multinivel
    // =========================================================
    public async Task<IActionResult> Index()
    {
        var arriendos = await _context.ArriendosAreaComun
            .Include(a => a.AreaComun)
            .Include(a => a.DomicilioHabitante)
                .ThenInclude(dh => dh.Domicilio)
            .Include(a => a.DomicilioHabitante)
                .ThenInclude(dh => dh.Habitante)
            .Where(a => a.Estado == EstadosGlobales.Activo)
            .OrderByDescending(a => a.Fecha)
            .ThenByDescending(a => a.HoraInicio)
            .AsNoTracking()
            .ToListAsync();

        return View(arriendos);
    }

    // =========================================================
    // DETAILS
    // =========================================================
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var arriendo = await _context.ArriendosAreaComun
            .Include(a => a.AreaComun)
            .Include(a => a.DomicilioHabitante)
                .ThenInclude(dh => dh.Domicilio)
            .Include(a => a.DomicilioHabitante)
                .ThenInclude(dh => dh.Habitante)
            .FirstOrDefaultAsync(m => m.IdArriendoAreaComun == id && m.Estado == EstadosGlobales.Activo);

        if (arriendo == null) return NotFound();

        return View(arriendo);
    }

    // =========================================================
    // CREATE - GET
    // =========================================================
    public async Task<IActionResult> Create()
    {
        await CargarListasAsync();
        var modeloInicial = new ArriendoAreaComun
        {
            Fecha = DateTime.Now.Date,
            HoraInicio = new TimeSpan(8, 0, 0),
            HoraFin = new TimeSpan(10, 0, 0),
            EstadoArriendo = "Reservado",
            Estado = EstadosGlobales.Activo
        };
        return View(modeloInicial);
    }

    // =========================================================
    // CREATE - POST (Validación de traslape y generación de cobro)
    // =========================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdAreaComun,IdDomicilioHabitante,Fecha,HoraInicio,HoraFin,PrecioHora,Total,EstadoArriendo,FechaLiberacion,Estado")] ArriendoAreaComun arriendoareacomun)
    {
        ModelState.Remove(nameof(arriendoareacomun.AreaComun));
        ModelState.Remove(nameof(arriendoareacomun.DomicilioHabitante));

        // 1. Validar coherencia de horas
        if (arriendoareacomun.HoraFin <= arriendoareacomun.HoraInicio)
        {
            ModelState.AddModelError(nameof(arriendoareacomun.HoraFin), "La hora de fin debe ser posterior a la hora de inicio.");
        }

        // 2. Bloqueo por choque de horarios en la misma fecha
        bool existeChoque = await _context.ArriendosAreaComun.AnyAsync(r =>
            r.IdAreaComun == arriendoareacomun.IdAreaComun &&
            r.Fecha.Date == arriendoareacomun.Fecha.Date &&
            r.Estado == EstadosGlobales.Activo &&
            r.EstadoArriendo != "Cancelado" &&
            ((arriendoareacomun.HoraInicio >= r.HoraInicio && arriendoareacomun.HoraInicio < r.HoraFin) ||
             (arriendoareacomun.HoraFin > r.HoraInicio && arriendoareacomun.HoraFin <= r.HoraFin) ||
             (arriendoareacomun.HoraInicio <= r.HoraInicio && arriendoareacomun.HoraFin >= r.HoraFin))
        );

        if (existeChoque)
        {
            ModelState.AddModelError(string.Empty, "El área común seleccionada ya se encuentra reservada en ese horario.");
        }

        if (ModelState.IsValid)
        {
            arriendoareacomun.Estado = EstadosGlobales.Activo;
            _context.Add(arriendoareacomun);
            await _context.SaveChangesAsync();

            // GENERACIÓN OPCIONAL DE CUOTA PENDIENTE PARA RECAUDACIÓN
            var domHab = await _context.DomicilioHabitantes.FirstOrDefaultAsync(dh => dh.IdDomicilioHabitante == arriendoareacomun.IdDomicilioHabitante);
            if (domHab != null && arriendoareacomun.Total > 0)
            {
                var nuevaCuotaArriendo = new Cuota
                {
                    IdDomicilio = domHab.IdDomicilio,
                    IdValorCuota = 3, // Ref: Reserva Cancha Sintética / Área Común
                    Anio = arriendoareacomun.Fecha.Year,
                    Mes = arriendoareacomun.Fecha.Month,
                    Valor = arriendoareacomun.Total,
                    Saldo = arriendoareacomun.Total,
                    FechaGeneracion = DateTime.Now,
                    EstadoCuota = "PENDIENTE",
                    Estado = EstadosGlobales.Activo
                };
                _context.Cuotas.Add(nuevaCuotaArriendo);
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Reserva registrada y cuota de cobro emitida correctamente.";
            return RedirectToAction(nameof(Index));
        }

        await CargarListasAsync(arriendoareacomun.IdAreaComun, arriendoareacomun.IdDomicilioHabitante);
        return View(arriendoareacomun);
    }

    // =========================================================
    // EDIT - GET
    // =========================================================
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var arriendoareacomun = await _context.ArriendosAreaComun.FindAsync(id);
        if (arriendoareacomun == null) return NotFound();

        await CargarListasAsync(arriendoareacomun.IdAreaComun, arriendoareacomun.IdDomicilioHabitante);
        return View(arriendoareacomun);
    }

    // =========================================================
    // EDIT - POST
    // =========================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("IdArriendoAreaComun,IdAreaComun,IdDomicilioHabitante,Fecha,HoraInicio,HoraFin,PrecioHora,Total,EstadoArriendo,FechaLiberacion,Estado")] ArriendoAreaComun arriendoareacomun)
    {
        if (id != arriendoareacomun.IdArriendoAreaComun) return NotFound();

        ModelState.Remove(nameof(arriendoareacomun.AreaComun));
        ModelState.Remove(nameof(arriendoareacomun.DomicilioHabitante));

        if (arriendoareacomun.HoraFin <= arriendoareacomun.HoraInicio)
        {
            ModelState.AddModelError(nameof(arriendoareacomun.HoraFin), "La hora de fin debe ser posterior a la hora de inicio.");
        }

        bool existeChoque = await _context.ArriendosAreaComun.AnyAsync(r =>
            r.IdArriendoAreaComun != id &&
            r.IdAreaComun == arriendoareacomun.IdAreaComun &&
            r.Fecha.Date == arriendoareacomun.Fecha.Date &&
            r.Estado == EstadosGlobales.Activo &&
            r.EstadoArriendo != "Cancelado" &&
            ((arriendoareacomun.HoraInicio >= r.HoraInicio && arriendoareacomun.HoraInicio < r.HoraFin) ||
             (arriendoareacomun.HoraFin > r.HoraInicio && arriendoareacomun.HoraFin <= r.HoraFin) ||
             (arriendoareacomun.HoraInicio <= r.HoraInicio && arriendoareacomun.HoraFin >= r.HoraFin))
        );

        if (existeChoque)
        {
            ModelState.AddModelError(string.Empty, "El área común seleccionada ya se encuentra reservada en ese horario.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                if (arriendoareacomun.EstadoArriendo == "Finalizado" || arriendoareacomun.EstadoArriendo == "Cancelado")
                {
                    arriendoareacomun.FechaLiberacion = DateTime.Now;
                }

                _context.Update(arriendoareacomun);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Arriendo actualizado correctamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ArriendoAreaComunExists(arriendoareacomun.IdArriendoAreaComun)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }

        await CargarListasAsync(arriendoareacomun.IdAreaComun, arriendoareacomun.IdDomicilioHabitante);
        return View(arriendoareacomun);
    }

    // =========================================================
    // DELETE - GET
    // =========================================================
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var arriendoareacomun = await _context.ArriendosAreaComun
            .Include(a => a.AreaComun)
            .Include(a => a.DomicilioHabitante)
                .ThenInclude(dh => dh.Domicilio)
            .Include(a => a.DomicilioHabitante)
                .ThenInclude(dh => dh.Habitante)
            .FirstOrDefaultAsync(m => m.IdArriendoAreaComun == id);

        if (arriendoareacomun == null) return NotFound();

        return View(arriendoareacomun);
    }

    // =========================================================
    // DELETE - POST
    // =========================================================
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var arriendoareacomun = await _context.ArriendosAreaComun.FindAsync(id);
        if (arriendoareacomun != null)
        {
            arriendoareacomun.Estado = EstadosGlobales.Inactivo;
            arriendoareacomun.EstadoArriendo = "Cancelado";
            arriendoareacomun.FechaLiberacion = DateTime.Now;
            await _context.SaveChangesAsync();
            TempData["Success"] = "El registro de arriendo fue anulado y el horario liberado.";
        }
        return RedirectToAction(nameof(Index));
    }

    // =========================================================
    // CAMBIO RÁPIDO DE ESTADO (DESDE INDEX)
    // =========================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, string nuevoEstado)
    {
        var arriendo = await _context.ArriendosAreaComun.FindAsync(id);
        if (arriendo != null)
        {
            arriendo.EstadoArriendo = nuevoEstado;
            if (nuevoEstado == "Finalizado" || nuevoEstado == "Cancelado")
            {
                arriendo.FechaLiberacion = DateTime.Now;
            }
            await _context.SaveChangesAsync();
            TempData["Success"] = $"El arriendo pasó a estado {nuevoEstado}.";
        }
        return RedirectToAction(nameof(Index));
    }

    private bool ArriendoAreaComunExists(int id)
    {
        return _context.ArriendosAreaComun.Any(e => e.IdArriendoAreaComun == id);
    }

    private async Task CargarListasAsync(int? idAreaSeleccionada = null, int? idDomicilioHabitanteSeleccionado = null)
    {
        var areas = await _context.AreasComunes
            .Where(a => a.Estado == EstadosGlobales.Activo)
            .Select(a => new { a.IdAreaComun, Nombre = $"{a.Nombre} (${a.PrecioHora:F2}/hr)" })
            .ToListAsync();
        ViewData["IdAreaComun"] = new SelectList(areas, "IdAreaComun", "Nombre", idAreaSeleccionada);

        var habitantes = await _context.DomicilioHabitantes
            .Include(dh => dh.Domicilio)
            .Include(dh => dh.Habitante)
            .Where(dh => dh.Estado == EstadosGlobales.Activo)
            .Select(dh => new {
                dh.IdDomicilioHabitante,
                Descripcion = $"Dpto {dh.Domicilio.Numero} - {dh.Habitante.Nombres} {dh.Habitante.Apellidos}"
            })
            .ToListAsync();
        ViewData["IdDomicilioHabitante"] = new SelectList(habitantes, "IdDomicilioHabitante", "Descripcion", idDomicilioHabitanteSeleccionado);
    }
}