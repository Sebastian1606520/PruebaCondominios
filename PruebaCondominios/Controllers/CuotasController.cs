using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Common.Extensions;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

public class CuotasController : Controller
{
    private readonly ApplicationDbContext _context;

    public CuotasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CUOTAS
    public async Task<IActionResult> Index(int? idCondominio, int? idDomicilio, int? anio, int? mes, string? estadoCuota)
    {
        ViewBag.HayFiltrosActivos = (idCondominio.HasValue && idCondominio.Value > 0) ||
                                    (idDomicilio.HasValue && idDomicilio.Value > 0) ||
                                    (anio.HasValue && anio.Value > 0) ||
                                    (mes.HasValue && mes.Value > 0) ||
                                    !string.IsNullOrEmpty(estadoCuota);

        var condominiosQuery = _context.Condominios.Where(c => c.Estado == EstadosGlobales.Activo);
        if (!User.TieneAccesoGlobal())
        {
            var idCondoUser = User.ObtenerIdCondominio();
            if (idCondoUser.HasValue)
            {
                condominiosQuery = condominiosQuery.Where(c => c.IdCondominio == idCondoUser.Value);
            }
        }
        var condominios = await condominiosQuery.ToListAsync();
        ViewData["IdCondominio"] = new SelectList(condominios, "IdCondominio", "Nombre", idCondominio);

        var aniosDisponibles = await _context.Cuotas.Select(c => c.Anio).Distinct().OrderByDescending(a => a).ToListAsync();
        if (!aniosDisponibles.Contains(DateTime.Now.Year)) aniosDisponibles.Add(DateTime.Now.Year);
        ViewData["Anio"] = new SelectList(aniosDisponibles, idCondominio.HasValue ? anio : null);

        var query = _context.Cuotas
            .Include(c => c.Domicilio).ThenInclude(d => d.Bloque).ThenInclude(b => b.Condominio)
            .Include(c => c.ValorCuota)
            .Where(c => c.Estado == EstadosGlobales.Activo)
            .AsQueryable();

        if (!User.TieneAccesoGlobal())
        {
            var idCondoUser = User.ObtenerIdCondominio();
            if (idCondoUser.HasValue)
            {
                query = query.Where(c => c.Domicilio.Bloque.IdCondominio == idCondoUser.Value);
            }
        }
        else if (idCondominio.HasValue && idCondominio.Value > 0)
        {
            query = query.Where(c => c.Domicilio.Bloque.IdCondominio == idCondominio.Value);
        }

        if (idCondominio.HasValue && idCondominio.Value > 0)
        {
            var domicilios = await _context.Domicilios
                .Include(d => d.Bloque)
                .Where(d => d.Bloque.IdCondominio == idCondominio.Value && d.Estado == EstadosGlobales.Activo)
                .Select(d => new { d.IdDomicilio, Descripcion = $"{d.Numero} - {d.Bloque.Nombre}" })
                .ToListAsync();
            ViewData["IdDomicilio"] = new SelectList(domicilios, "IdDomicilio", "Descripcion", idDomicilio);
        }

        if (idDomicilio.HasValue && idDomicilio.Value > 0) query = query.Where(c => c.IdDomicilio == idDomicilio.Value);
        if (anio.HasValue && anio.Value > 0) query = query.Where(c => c.Anio == anio.Value);
        if (mes.HasValue && mes.Value > 0) query = query.Where(c => c.Mes == mes.Value);
        if (!string.IsNullOrEmpty(estadoCuota)) query = query.Where(c => c.EstadoCuota == estadoCuota);

        var cuotasFiltradas = await query
            .OrderByDescending(c => c.Anio)
            .ThenByDescending(c => c.Mes)
            .ThenBy(c => c.Domicilio.Numero)
            .AsNoTracking()
            .ToListAsync();

        return View(cuotasFiltradas);
    }

    // GET: CUOTAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var cuota = await _context.Cuotas
            .Include(c => c.Domicilio).ThenInclude(d => d.Bloque).ThenInclude(b => b.Condominio)
            .Include(c => c.ValorCuota)
            .FirstOrDefaultAsync(m => m.IdCuota == id);

        if (cuota == null) return NotFound();
        return View(cuota);
    }

    // GET: CUOTAS/Create
    public async Task<IActionResult> Create()
    {
        await CargarFiltrosInicialesAsync();
        return View();
    }

    // ENDPOINT AJAX: Obtener Domicilios OCUPADOS por Condominio
    [HttpGet]
    [Produces("application/json")]
    public async Task<IActionResult> ObtenerDomiciliosPorCondominio(int idCondominio)
    {
        if (idCondominio <= 0)
            return BadRequest(new { mensaje = "ID de condominio inválido." });

        var domicilios = await _context.Domicilios
            .AsNoTracking()
            .Where(d => d.Bloque != null
                     && d.Bloque.IdCondominio == idCondominio
                     && d.Estado == EstadosGlobales.Activo
                     && d.DomicilioHabitantes.Any(dh => dh.Estado == EstadosGlobales.Activo)) // SOLO DEPARTAMENTOS OCUPADOS
            .Select(d => new
            {
                idDomicilio = d.IdDomicilio,
                descripcion = $"Dpto {d.Numero} - {(d.Bloque != null ? d.Bloque.Nombre : "Sin Bloque")} (" +
                              d.DomicilioHabitantes
                                  .Where(dh => dh.Estado == EstadosGlobales.Activo)
                                  .Select(dh => dh.Habitante.Nombres + " " + dh.Habitante.Apellidos)
                                  .FirstOrDefault() + ")"
            })
            .ToListAsync();

        return Ok(domicilios);
    }

    // POST: CUOTAS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("IdDomicilio,IdValorCuota")] Cuota cuotaBase,
        decimal? montoTotal,
        int numeroCuotas = 1)
    {
        // 1. EXTRAER EL MONTO INGRESADO POR EL USUARIO
        if (!montoTotal.HasValue || montoTotal.Value <= 0)
        {
            if (decimal.TryParse(Request.Form["montoTotal"], out decimal montoForm))
            {
                montoTotal = montoForm;
            }
        }

        if (numeroCuotas < 1)
        {
            if (int.TryParse(Request.Form["numeroCuotas"], out int cuotasForm))
            {
                numeroCuotas = cuotasForm;
            }
            else
            {
                numeroCuotas = 1;
            }
        }

        // 2. LIMPIAR EL MODELSTATE DE PROPIEDADES QUE SE CALCULAN EN EL SERVIDOR
        ModelState.Remove(nameof(cuotaBase.Domicilio));
        ModelState.Remove(nameof(cuotaBase.ValorCuota));
        ModelState.Remove(nameof(cuotaBase.Pagos));
        ModelState.Remove(nameof(cuotaBase.EstadoCuota));
        ModelState.Remove(nameof(cuotaBase.Estado));
        ModelState.Remove(nameof(cuotaBase.Anio));
        ModelState.Remove(nameof(cuotaBase.Mes));
        ModelState.Remove(nameof(cuotaBase.Valor));
        ModelState.Remove(nameof(cuotaBase.Saldo));
        ModelState.Remove(nameof(cuotaBase.FechaGeneracion));
        ModelState.Remove("montoTotal");
        ModelState.Remove("numeroCuotas");

        // 3. REGLA DE MONTO MANUAL O DESDE LA TARIFA DE REFERENCIA
        decimal valorFinalEmitir = montoTotal ?? 0;
        if (valorFinalEmitir <= 0 && cuotaBase.IdValorCuota > 0)
        {
            var tarifaBase = await _context.ValoresCuota.FindAsync(cuotaBase.IdValorCuota);
            if (tarifaBase != null)
            {
                valorFinalEmitir = tarifaBase.Valor;
            }
        }

        if (cuotaBase.IdDomicilio <= 0)
        {
            ModelState.AddModelError(nameof(cuotaBase.IdDomicilio), "Debe seleccionar un departamento válido.");
        }
        else
        {
            // GUARDIÁN DE SEGURIDAD EN SERVIDOR: Verificar que el departamento esté OCUPADO
            bool estaOcupado = await _context.DomicilioHabitantes
                .AnyAsync(dh => dh.IdDomicilio == cuotaBase.IdDomicilio && dh.Estado == EstadosGlobales.Activo);

            if (!estaOcupado)
            {
                ModelState.AddModelError(nameof(cuotaBase.IdDomicilio), "No se pueden emitir cuotas a departamentos desocupados o sin residente activo.");
            }
        }

        if (valorFinalEmitir <= 0)
        {
            ModelState.AddModelError(string.Empty, "Debe ingresar un monto total a emitir mayor a $0.00.");
        }

        if (cuotaBase.IdValorCuota <= 0)
        {
            var convenioLibre = await _context.ValoresCuota.FirstOrDefaultAsync(v => v.Valor == 0 || v.Descripcion.Contains("Convenio"));
            cuotaBase.IdValorCuota = convenioLibre?.IdValorCuota ?? 4;
        }

        // 4. GENERAR REGISTROS EN BASE DE DATOS
        if (ModelState.IsValid)
        {
            decimal valorPorCuota = Math.Round(valorFinalEmitir / numeroCuotas, 2);
            var listaNuevasCuotas = new List<Cuota>();

            int anioIterativo = DateTime.Now.Year;
            int mesIterativo = DateTime.Now.Month;

            for (int i = 0; i < numeroCuotas; i++)
            {
                listaNuevasCuotas.Add(new Cuota
                {
                    IdDomicilio = cuotaBase.IdDomicilio,
                    IdValorCuota = cuotaBase.IdValorCuota,
                    Anio = anioIterativo,
                    Mes = mesIterativo,
                    Valor = valorPorCuota,
                    Saldo = valorPorCuota,
                    FechaGeneracion = DateTime.Now,
                    EstadoCuota = "PENDIENTE",
                    Estado = EstadosGlobales.Activo
                });

                mesIterativo++;
                if (mesIterativo > 12)
                {
                    mesIterativo = 1;
                    anioIterativo++;
                }
            }

            _context.Cuotas.AddRange(listaNuevasCuotas);
            await _context.SaveChangesAsync();

            TempData["Success"] = numeroCuotas == 1
                ? $"Se emitió la cuota individual por ${valorFinalEmitir:F2} correctamente."
                : $"Se generó exitosamente el plan de {numeroCuotas} cuotas de ${valorPorCuota:F2} cada una (Total: ${valorFinalEmitir:F2}).";

            return RedirectToAction(nameof(Index));
        }

        var domicilio = await _context.Domicilios.Include(d => d.Bloque).FirstOrDefaultAsync(d => d.IdDomicilio == cuotaBase.IdDomicilio);
        await CargarFiltrosInicialesAsync(domicilio?.Bloque?.IdCondominio, cuotaBase.IdValorCuota);
        return View(cuotaBase);
    }

    // GET: CUOTAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var cuota = await _context.Cuotas.Include(c => c.Domicilio).ThenInclude(d => d.Bloque).FirstOrDefaultAsync(c => c.IdCuota == id);
        if (cuota == null) return NotFound();

        await CargarFiltrosInicialesAsync(cuota.Domicilio?.Bloque?.IdCondominio, cuota.IdValorCuota);
        return View(cuota);
    }

    // POST: CUOTAS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("IdCuota,IdDomicilio,IdValorCuota,Anio,Mes,Valor,Saldo,FechaGeneracion,EstadoCuota,Estado")] Cuota cuota)
    {
        if (id != cuota.IdCuota) return NotFound();

        ModelState.Remove(nameof(cuota.Domicilio));
        ModelState.Remove(nameof(cuota.ValorCuota));
        ModelState.Remove(nameof(cuota.Pagos));

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(cuota);
                await _context.SaveChangesAsync();
                TempData["Success"] = "La cuota se actualizó correctamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CuotaExists(cuota.IdCuota)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }

        var domicilio = await _context.Domicilios.Include(d => d.Bloque).FirstOrDefaultAsync(d => d.IdDomicilio == cuota.IdDomicilio);
        await CargarFiltrosInicialesAsync(domicilio?.Bloque?.IdCondominio, cuota.IdValorCuota);
        return View(cuota);
    }

    // GET: CUOTAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var cuota = await _context.Cuotas
            .Include(c => c.Domicilio).ThenInclude(d => d.Bloque)
            .Include(c => c.ValorCuota)
            .FirstOrDefaultAsync(m => m.IdCuota == id);

        if (cuota == null) return NotFound();
        return View(cuota);
    }

    // POST: CUOTAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cuota = await _context.Cuotas.FindAsync(id);
        if (cuota != null)
        {
            cuota.Estado = EstadosGlobales.Inactivo;
            await _context.SaveChangesAsync();
            TempData["Success"] = "La cuota fue desactivada correctamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    private bool CuotaExists(int id)
    {
        return _context.Cuotas.Any(e => e.IdCuota == id);
    }

    private async Task CargarFiltrosInicialesAsync(int? idCondominioSeleccionado = null, int? idValorCuotaSeleccionado = null)
    {
        var condominiosQuery = _context.Condominios.Where(c => c.Estado == EstadosGlobales.Activo);
        if (!User.TieneAccesoGlobal())
        {
            var idCondoUser = User.ObtenerIdCondominio();
            if (idCondoUser.HasValue)
            {
                condominiosQuery = condominiosQuery.Where(c => c.IdCondominio == idCondoUser.Value);
            }
        }

        var condominios = await condominiosQuery.ToListAsync();
        ViewData["IdCondominio"] = new SelectList(condominios, "IdCondominio", "Nombre", idCondominioSeleccionado);

        var valoresCuota = await _context.ValoresCuota
            .Where(v => v.Estado == EstadosGlobales.Activo)
            .Select(v => new {
                v.IdValorCuota,
                Descripcion = v.Valor > 0 ? $"{v.Descripcion} (${v.Valor:F2})" : v.Descripcion
            })
            .ToListAsync();

        ViewData["IdValorCuota"] = new SelectList(valoresCuota, "IdValorCuota", "Descripcion", idValorCuotaSeleccionado);
    }
}   