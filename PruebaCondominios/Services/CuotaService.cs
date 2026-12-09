using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

namespace PruebaCondominios.Services
{
    public class CuotaService : ICuotaService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CuotaService> _logger;

        public CuotaService(ApplicationDbContext context, ILogger<CuotaService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> GenerarCuotasMensualesAsync(int anio, int mes)
        {
            int totalCuotasGeneradas = 0;

            // 1. Obtener todos los condominios activos
            var condominiosActivos = await _context.Condominios
                .Where(c => c.Estado == "ACT")
                .ToListAsync();

            foreach (var condominio in condominiosActivos)
            {
                // 2. Buscar la tarifa de alícuota vigente para el condominio
                var valorCuotaVigente = await _context.ValoresCuota
                    .Where(v => v.IdCondominio == condominio.IdCondominio
                             && v.Estado == "ACT"
                             && (v.FechaFin == null || v.FechaFin >= DateTime.Now))
                    .OrderByDescending(v => v.FechaInicio)
                    .FirstOrDefaultAsync();

                if (valorCuotaVigente == null)
                {
                    _logger.LogWarning($"El condominio {condominio.Nombre} (ID: {condominio.IdCondominio}) no tiene una tarifa activa en ValoresCuota.");
                    continue;
                }

                // 3. Obtener los departamentos activos pertenecientes a los bloques activos del condominio
                var domiciliosActivos = await _context.Domicilios
                    .Include(d => d.Bloque)
                    .Where(d => d.Bloque.IdCondominio == condominio.IdCondominio
                             && d.Estado == "ACT"
                             && d.Bloque.Estado == "ACT")
                    .ToListAsync();

                var nuevasCuotas = new List<Cuota>();

                foreach (var domicilio in domiciliosActivos)
                {
                    // 4. Evitar emitir cuotas duplicadas para el mismo mes/año
                    bool yaExiste = await _context.Cuotas
                        .AnyAsync(c => c.IdDomicilio == domicilio.IdDomicilio
                                    && c.Anio == anio
                                    && c.Mes == mes);

                    if (!yaExiste)
                    {
                        var nuevaCuota = new Cuota
                        {
                            IdDomicilio = domicilio.IdDomicilio,
                            IdValorCuota = valorCuotaVigente.IdValorCuota,
                            Anio = anio,
                            Mes = mes,
                            Valor = valorCuotaVigente.Valor,
                            Saldo = valorCuotaVigente.Valor, // Inicia debiendo el 100% de la alícuota
                            FechaGeneracion = DateTime.Now,
                            EstadoCuota = "PENDIENTE",
                            Estado = "ACT",
                            FechaCreacion = DateTime.Now,
                            NombreUsuarioCreacion = "SistemaAutomatico",
                            MensajeAuditoria = $"Emisión automática de cuota mensual {mes}/{anio}"
                        };

                        nuevasCuotas.Add(nuevaCuota);
                    }
                }

                if (nuevasCuotas.Any())
                {
                    await _context.Cuotas.AddRangeAsync(nuevasCuotas);
                    totalCuotasGeneradas += nuevasCuotas.Count;
                }
            }

            if (totalCuotasGeneradas > 0)
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Se generaron {totalCuotasGeneradas} cuotas para el periodo {mes}/{anio}.");
            }

            return totalCuotasGeneradas;
        }
    }
}