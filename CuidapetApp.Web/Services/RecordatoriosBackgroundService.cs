using CuidapetApp.Data.Entities.Settings;
using CuidapetApp.Data.Services;
using Microsoft.Extensions.Options;

namespace CuidapetApp.Web.Services
{
    /// <summary>
    /// Tarea en segundo plano que revisa periódicamente las suscripciones y envía los recordatorios por WhatsApp
    /// (RF-01, RF-07) y los avisos de renovación pendiente a la clínica (RF-08).
    /// Hace una revisión al arrancar y luego cada AppSettings:IntervaloRecordatoriosMinutos.
    /// </summary>
    public class RecordatoriosBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IFechaActual _fecha;
        private readonly AppSettings _settings;
        private readonly ILogger<RecordatoriosBackgroundService> _logger;

        public RecordatoriosBackgroundService(IServiceScopeFactory scopeFactory, IFechaActual fecha,
            IOptions<AppSettings> settings, ILogger<RecordatoriosBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _fecha = fecha;
            _settings = settings.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var intervalo = TimeSpan.FromMinutes(Math.Max(1, _settings.IntervaloRecordatoriosMinutos));
            using var timer = new PeriodicTimer(intervalo);

            do
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var recordatorios = scope.ServiceProvider.GetRequiredService<IRecordatorioService>();
                    await recordatorios.ProcesarAsync(_fecha.Hoy, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al revisar los recordatorios de tratamientos continuos.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
    }
}
