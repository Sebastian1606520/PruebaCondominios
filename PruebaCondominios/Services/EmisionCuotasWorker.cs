namespace PruebaCondominios.Services
{
    public class EmisionCuotasWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<EmisionCuotasWorker> _logger;

        public EmisionCuotasWorker(IServiceProvider serviceProvider, ILogger<EmisionCuotasWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Servicio de Emisión Automática de Cuotas iniciado en segundo plano.");

            while (!stoppingToken.IsCancellationRequested)
            {
                var ahora = DateTime.Now;

                // Se ejecuta automáticamente el día 1 de cada mes a la medianoche
                if (ahora.Day == 1 && ahora.Hour == 0)
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var cuotaService = scope.ServiceProvider.GetRequiredService<ICuotaService>();
                        _logger.LogInformation("Ejecutando proceso mensual de generación de cuotas...");

                        await cuotaService.GenerarCuotasMensualesAsync(ahora.Year, ahora.Month);
                    }

                    // Espera 23 horas para evitar re-ejecuciones continuas en la misma hora del día 1
                    await Task.Delay(TimeSpan.FromHours(23), stoppingToken);
                }

                // Revisa el reloj cada 30 minutos
                await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
            }
        }
    }
}