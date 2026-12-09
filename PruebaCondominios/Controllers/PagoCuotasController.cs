using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Data;
using PruebaCondominios.Models;
using PruebaCondominios.Common.Constants;

public class PagoCuotasController : Controller
{
    private readonly ApplicationDbContext _context;

    public PagoCuotasController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var pagos = await _context.PagosCuotas
            .Include(p => p.Cuota).ThenInclude(c => c.Domicilio).ThenInclude(d => d.Bloque).ThenInclude(b => b.Condominio)
            .Include(p => p.CuentaBancaria).ThenInclude(cb => cb.Banco)
            .Include(p => p.FormaPago)
            .AsNoTracking()
            .OrderByDescending(p => p.FechaPago)
            .ToListAsync();

        return View(pagos);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var pagocuota = await _context.PagosCuotas
            .Include(p => p.Cuota).ThenInclude(c => c.Domicilio).ThenInclude(d => d.Bloque)
            .Include(p => p.CuentaBancaria).ThenInclude(cb => cb.Banco)
            .Include(p => p.FormaPago)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdPagoCuota == id);

        if (pagocuota == null) return NotFound();

        return View(pagocuota);
    }

    public async Task<IActionResult> Create(int? idCuotaSeleccionada)
    {
        await CargarCatalogosGlobalesAsync();
        ViewBag.IdCuotaSeleccionada = idCuotaSeleccionada;
        return View();
    }

    [HttpGet]
    [Produces("application/json")]
    public async Task<IActionResult> ObtenerDomiciliosPorCondominio(int idCondominio)
    {
        if (idCondominio <= 0) return BadRequest(new { mensaje = "ID de condominio inválido." });

        var domicilios = await _context.Domicilios
            .AsNoTracking()
            .Where(d => d.Bloque != null && d.Bloque.IdCondominio == idCondominio && d.Estado == EstadosGlobales.Activo)
            .Select(d => new
            {
                idDomicilio = d.IdDomicilio,
                descripcion = $"{d.Numero} - {(d.Bloque != null ? d.Bloque.Nombre : "Sin Bloque")}"
            })
            .ToListAsync();

        return Ok(domicilios);
    }

    [HttpGet]
    [Produces("application/json")]
    public async Task<IActionResult> ObtenerCuotasPendientesPorDomicilio(int idDomicilio)
    {
        if (idDomicilio <= 0) return BadRequest(new { mensaje = "ID de domicilio inválido." });

        var cuotas = await _context.Cuotas
            .Include(c => c.ValorCuota)
            .AsNoTracking()
            .Where(c => c.IdDomicilio == idDomicilio && c.Saldo > 0 && c.EstadoCuota != "PAGADA" && c.Estado == EstadosGlobales.Activo)
            .OrderBy(c => c.Anio)
            .ThenBy(c => c.Mes)
            .Select(c => new
            {
                idCuota = c.IdCuota,
                saldo = c.Saldo,
                montoTotal = c.Valor,
                descripcion = $"{c.Anio} - Mes {c.Mes:00} | Saldo: ${c.Saldo:F2} (Total: ${c.Valor:F2})"
            })
            .ToListAsync();

        return Ok(cuotas);
    }

    [HttpGet]
    [Produces("application/json")]
    public async Task<IActionResult> ObtenerCuentasBancariasPorCondominio(int idCondominio)
    {
        if (idCondominio <= 0) return BadRequest(new { mensaje = "ID de condominio inválido." });

        var cuentas = await _context.CuentasBancarias
            .Include(cb => cb.Banco)
            .AsNoTracking()
            .Where(cb => cb.IdCondominio == idCondominio && cb.Estado == EstadosGlobales.Activo)
            .Select(cb => new
            {
                idCuentaBancaria = cb.IdCuentaBancaria,
                descripcion = $"{cb.Banco.Nombre} - {cb.TipoCuenta} ({cb.NumeroCuenta})"
            })
            .ToListAsync();

        return Ok(cuentas);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdPagoCuota,IdCuota,IdCuentaBancaria,IdFormaPago,ValorPagado,FechaPago,Referencia,Observacion,Estado")] PagoCuota pagocuota)
    {
        ModelState.Remove(nameof(pagocuota.Cuota));
        ModelState.Remove(nameof(pagocuota.CuentaBancaria));
        ModelState.Remove(nameof(pagocuota.FormaPago));
        ModelState.Remove(nameof(pagocuota.ComprobantePago));
        ModelState.Remove(nameof(pagocuota.EstadoPago));

        if (ModelState.IsValid)
        {
            var cuota = await _context.Cuotas.FirstOrDefaultAsync(c => c.IdCuota == pagocuota.IdCuota);

            if (cuota == null)
            {
                ModelState.AddModelError(string.Empty, "La cuota seleccionada no existe.");
            }
            else if (pagocuota.ValorPagado <= 0)
            {
                ModelState.AddModelError(nameof(pagocuota.ValorPagado), "El monto a pagar debe ser mayor a $0.00.");
            }
            else if (pagocuota.ValorPagado > cuota.Saldo)
            {
                ModelState.AddModelError(nameof(pagocuota.ValorPagado), $"El valor pagado (${pagocuota.ValorPagado:F2}) no puede superar el saldo pendiente (${cuota.Saldo:F2}).");
            }
            else
            {
                using var transaccion = await _context.Database.BeginTransactionAsync();
                try
                {
                    // 1. Asignar campos según definición del script SQL (EstadoPago es nvarchar(3))
                    pagocuota.FechaPago = DateTime.Now;
                    pagocuota.FechaCreacion = DateTime.Now;
                    pagocuota.EstadoPago = "ACT";
                    pagocuota.Estado = EstadosGlobales.Activo;
                    _context.PagosCuotas.Add(pagocuota);

                    // 2. Actualizar saldo y estado de la cuota
                    cuota.Saldo -= pagocuota.ValorPagado;
                    cuota.EstadoCuota = (cuota.Saldo <= 0) ? "PAGADA" : "PARCIAL";
                    _context.Update(cuota);

                    await _context.SaveChangesAsync();

                    // 3. Verificar o insertar el tipo de movimiento de ingreso (Naturaleza es nvarchar(3))
                    var tipoIngreso = await _context.TiposMovimiento.FirstOrDefaultAsync(t => t.Nombre.Contains("Ingreso") || t.Nombre.Contains("INGRESO"));
                    if (tipoIngreso == null)
                    {
                        tipoIngreso = new TipoMovimiento
                        {
                            Nombre = "INGRESO",
                            Naturaleza = "ING",
                            Descripcion = "Ingreso por recaudación de alícuotas",
                            Estado = EstadosGlobales.Activo,
                            FechaCreacion = DateTime.Now
                        };
                        _context.TiposMovimiento.Add(tipoIngreso);
                        await _context.SaveChangesAsync();
                    }

                    // 4. Generar NumeroMovimiento compacto (Máximo 20 caracteres para entrar en nvarchar(30))
                    string codigoSufijo = Guid.NewGuid().ToString("N").Substring(0, 4).ToUpper();
                    string numMov = $"PAGO-{pagocuota.IdPagoCuota}-{DateTime.Now:mm ss}-{codigoSufijo}".Replace(" ", "");

                    var movimientoIngreso = new Movimiento
                    {
                        IdPagoCuota = pagocuota.IdPagoCuota,
                        IdCuentaBancaria = pagocuota.IdCuentaBancaria,
                        IdTipoMovimiento = tipoIngreso.IdTipoMovimiento,
                        NumeroMovimiento = numMov.Length > 30 ? numMov.Substring(0, 30) : numMov,
                        Fecha = DateTime.Now,
                        Concepto = $"Recaudación Cuota Periodo {cuota.Mes}/{cuota.Anio}",
                        ValorTotal = pagocuota.ValorPagado,
                        Observacion = string.IsNullOrEmpty(pagocuota.Referencia) ? "Pago de alícuota" : $"Ref: {pagocuota.Referencia}",
                        EstadoMovimiento = "ACT",
                        Estado = EstadosGlobales.Activo,
                        FechaCreacion = DateTime.Now
                    };
                    _context.Movimientos.Add(movimientoIngreso);
                    await _context.SaveChangesAsync();

                    // 5. Crear el DetalleMovimiento
                    var detalleMovimiento = new DetalleMovimiento
                    {
                        IdMovimiento = movimientoIngreso.IdMovimiento,
                        Concepto = $"Recaudación Cuota Periodo {cuota.Mes}/{cuota.Anio} - Dpto #{cuota.IdDomicilio}",
                        Cantidad = 1,
                        ValorUnitario = pagocuota.ValorPagado,
                        Subtotal = pagocuota.ValorPagado,
                        Observacion = string.IsNullOrEmpty(pagocuota.Referencia) ? "Pago de alícuota" : $"Ref: {pagocuota.Referencia}",
                        Estado = EstadosGlobales.Activo,
                        FechaCreacion = DateTime.Now
                    };
                    _context.DetalleMovimientos.Add(detalleMovimiento);

                    await _context.SaveChangesAsync();
                    await transaccion.CommitAsync();

                    TempData["Success"] = "El pago fue registrado y procesado exitosamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await transaccion.RollbackAsync();
                    string errorDetallado = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    ModelState.AddModelError(string.Empty, "Error en BD: " + errorDetallado);
                }
            }
        }

        await CargarCatalogosGlobalesAsync(pagocuota.IdFormaPago);
        return View(pagocuota);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var pagocuota = await _context.PagosCuotas
            .Include(p => p.Cuota).ThenInclude(c => c.Domicilio)
            .Include(p => p.CuentaBancaria).ThenInclude(cb => cb.Banco)
            .Include(p => p.FormaPago)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdPagoCuota == id);

        if (pagocuota == null) return NotFound();

        return View(pagocuota);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var pagocuota = await _context.PagosCuotas.FindAsync(id);
        if (pagocuota != null)
        {
            using var transaccion = await _context.Database.BeginTransactionAsync();
            try
            {
                var cuota = await _context.Cuotas.FindAsync(pagocuota.IdCuota);
                if (cuota != null)
                {
                    cuota.Saldo += pagocuota.ValorPagado;
                    cuota.EstadoCuota = (cuota.Saldo >= cuota.Valor) ? "PENDIENTE" : "PARCIAL";
                    _context.Update(cuota);
                }

                var movimientoAsociado = await _context.Movimientos
                    .Include(m => m.DetallesMovimiento)
                    .FirstOrDefaultAsync(m => m.IdPagoCuota == pagocuota.IdPagoCuota);

                if (movimientoAsociado != null)
                {
                    _context.DetalleMovimientos.RemoveRange(movimientoAsociado.DetallesMovimiento);
                    _context.Movimientos.Remove(movimientoAsociado);
                }

                _context.PagosCuotas.Remove(pagocuota);
                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                TempData["Success"] = "El pago fue anulado y el saldo restituido a la cuota.";
            }
            catch (Exception ex)
            {
                await transaccion.RollbackAsync();
                TempData["Error"] = "No se pudo anular el pago: " + ex.Message;
            }
        }

        return RedirectToAction(nameof(Index));
    }

    private bool PagoCuotaExists(int id)
    {
        return _context.PagosCuotas.Any(e => e.IdPagoCuota == id);
    }

    private async Task CargarCatalogosGlobalesAsync(int? idFormaPago = null)
    {
        ViewData["IdCondominio"] = new SelectList(await _context.Condominios.Where(c => c.Estado == EstadosGlobales.Activo).ToListAsync(), "IdCondominio", "Nombre");
        ViewData["IdFormaPago"] = new SelectList(await _context.FormasPago.Where(f => f.Estado == EstadosGlobales.Activo).ToListAsync(), "IdFormaPago", "Nombre", idFormaPago);
    }
}