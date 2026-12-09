using System.Buffers.Text;
using System.Security.Cryptography;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Entities.Settings;
using CuidapetApp.Data.Interfaces;
using CuidapetApp.Data.Services.Integraciones;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CuidapetApp.Data.Services
{
    public class RecordatorioService : IRecordatorioService
    {
        private readonly ISuscripcionRepository _suscripcionRepository;
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IWhatsAppSender _whatsApp;
        private readonly AppSettings _settings;
        private readonly ILogger<RecordatorioService> _logger;

        public RecordatorioService(ISuscripcionRepository suscripcionRepository, IPedidoRepository pedidoRepository,
            IWhatsAppSender whatsApp, IOptions<AppSettings> settings, ILogger<RecordatorioService> logger)
        {
            _suscripcionRepository = suscripcionRepository;
            _pedidoRepository = pedidoRepository;
            _whatsApp = whatsApp;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<ResumenRecordatoriosDto> ProcesarAsync(DateOnly hoy, CancellationToken cancellationToken = default)
        {
            var resumen = new ResumenRecordatoriosDto { Fecha = hoy };

            await CandadoTratamientos.Escritura.WaitAsync(cancellationToken);
            try
            {
                var suscripciones = await _suscripcionRepository.GetActivasParaRecordatoriosAsync();

                // Mediodía: la vigencia de la receta se evalúa sobre el día completo, no sobre la hora de ejecución.
                var momento = hoy.ToDateTime(new TimeOnly(12, 0));

                foreach (var suscripcion in suscripciones)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    try
                    {
                        await ProcesarSuscripcionAsync(suscripcion, hoy, momento, resumen);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        // Un fallo con un tutor no debe impedir los recordatorios de los demás.
                        _logger.LogError(ex, "No se pudo procesar la suscripción {SuscripcionId} el {Fecha}.", suscripcion.Id, hoy);
                    }
                }
            }
            finally
            {
                CandadoTratamientos.Escritura.Release();
            }

            if (resumen.PrimerosEnviados + resumen.SegundosEnviados + resumen.RenovacionesPendientes > 0)
                _logger.LogInformation("{Resumen}", resumen.ToString());

            return resumen;
        }

        #region Auxiliares privados
        private async Task ProcesarSuscripcionAsync(Suscripcion suscripcion, DateOnly hoy, DateTime momento,
            ResumenRecordatoriosDto resumen)
        {
            var mascota = suscripcion.Mascota;
            var tutor = mascota?.Tutor;
            var clinica = tutor?.Clinica;

            // Regla de negocio: solo se renuevan tratamientos con receta activa.
            if (mascota is null || tutor is null || clinica is null || !clinica.Activa || !suscripcion.Vigente(momento))
                return;

            var fecha = suscripcion.FechaReposicion;
            if (fecha == default) return; // Suscripción sin fecha de reposición: aún no participa de la HU-001.

            var enviados = suscripcion.Recordatorios.Where(r => r.FechaReposicion == fecha).Select(r => r.Tipo).ToList();

            // RF-01 / Criterio 1: primer recordatorio desde N días antes de la fecha de reposición.
            if (hoy >= fecha.AddDays(-_settings.DiasAntesPrimerRecordatorio) && hoy < fecha
                && !enviados.Contains(TipoRecordatorio.Primero))
            {
                var enlace = await ObtenerOCrearEnlaceAsync(suscripcion, fecha);
                var texto =
                    $"Hola {tutor.Nombre}, le recordamos que el tratamiento «{suscripcion.Tratamiento}» de {mascota.Nombre} " +
                    $"({suscripcion.Producto}, {suscripcion.Dosis}) debe reponerse el {FormatoLocal.Fecha(fecha)}. " +
                    $"Renueve, pague y programe la entrega aquí: {UrlEnlace(enlace)} — {clinica.Nombre}";

                await EnviarYRegistrarAsync(suscripcion, enlace, fecha, TipoRecordatorio.Primero, tutor, texto);
                resumen.PrimerosEnviados++;
            }

            // RF-07 / Criterio 4: segundo y último recordatorio el día de la reposición, con el mismo enlace.
            if (hoy >= fecha && !enviados.Contains(TipoRecordatorio.Segundo))
            {
                var enlace = await ObtenerOCrearEnlaceAsync(suscripcion, fecha);
                var texto =
                    $"Hola {tutor.Nombre}, hoy toca reponer el tratamiento «{suscripcion.Tratamiento}» de {mascota.Nombre} " +
                    $"y aún no hemos recibido su renovación. Para que no se salte ninguna dosis, puede renovarlo desde este enlace: " +
                    $"{UrlEnlace(enlace)} — {clinica.Nombre}";

                await EnviarYRegistrarAsync(suscripcion, enlace, fecha, TipoRecordatorio.Segundo, tutor, texto);
                resumen.SegundosEnviados++;
            }

            // RF-08 / Criterio 4: pasados los días de gracia sin renovar, la clínica debe dar seguimiento.
            if (hoy >= fecha.AddDays(_settings.DiasGraciaRenovacion) && !suscripcion.RenovacionPendiente)
            {
                suscripcion.RenovacionPendiente = true;

                _pedidoRepository.AddNotificacion(new NotificacionClinica
                {
                    ClinicaId = clinica.Id,
                    SuscripcionId = suscripcion.Id,
                    Tipo = TipoNotificacionClinica.RenovacionPendiente,
                    Mensaje = $"{tutor.Nombre} no ha renovado «{suscripcion.Tratamiento}» de {mascota.Nombre} " +
                              $"(reposición del {fecha:dd/MM/yyyy}). Comuníquese al {tutor.TelefonoWhatsApp} para dar seguimiento.",
                    CreatedAt = DateTime.UtcNow
                });

                await _suscripcionRepository.SaveChangesAsync();
                resumen.RenovacionesPendientes++;

                _logger.LogInformation("Suscripción {SuscripcionId} marcada como renovación pendiente.", suscripcion.Id);
            }
        }

        /// <summary>Reutiliza el enlace de esta fecha de reposición (el segundo recordatorio lleva el mismo enlace) o crea uno nuevo.</summary>
        private async Task<EnlaceRenovacion> ObtenerOCrearEnlaceAsync(Suscripcion suscripcion, DateOnly fecha)
        {
            var existente = suscripcion.Enlaces.FirstOrDefault(e => e.FechaReposicion == fecha && !e.Usado);
            if (existente is not null) return existente;

            string token;
            do
            {
                token = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
            } while (await _suscripcionRepository.ExistsTokenAsync(token));

            return new EnlaceRenovacion
            {
                Token = token,
                SuscripcionId = suscripcion.Id,
                FechaReposicion = fecha,
                CreatedAt = DateTime.UtcNow
            };
        }

        /// <summary>
        /// Primero envía y luego registra: si el envío falla no queda marcado como enviado y se reintenta en la próxima revisión.
        /// </summary>
        private async Task EnviarYRegistrarAsync(Suscripcion suscripcion, EnlaceRenovacion enlace, DateOnly fecha,
            TipoRecordatorio tipo, Tutor tutor, string texto)
        {
            await _whatsApp.EnviarAsync(tutor.TelefonoWhatsApp, texto, tutor.ClinicaId);

            if (enlace.Id == 0 && !suscripcion.Enlaces.Contains(enlace))
            {
                suscripcion.Enlaces.Add(enlace);
                _suscripcionRepository.AddEnlace(enlace);
            }

            var recordatorio = new RecordatorioEnviado
            {
                SuscripcionId = suscripcion.Id,
                FechaReposicion = fecha,
                Tipo = tipo,
                EnviadoAt = DateTime.UtcNow
            };
            suscripcion.Recordatorios.Add(recordatorio);
            _suscripcionRepository.AddRecordatorio(recordatorio);

            await _suscripcionRepository.SaveChangesAsync();

            _logger.LogInformation("Recordatorio {Tipo} enviado para la suscripción {SuscripcionId} (reposición {Fecha}).",
                tipo, suscripcion.Id, fecha);
        }

        private string UrlEnlace(EnlaceRenovacion enlace) => EnlaceRenovacionUrl.Crear(_settings, enlace.Token);
        #endregion
    }
}
