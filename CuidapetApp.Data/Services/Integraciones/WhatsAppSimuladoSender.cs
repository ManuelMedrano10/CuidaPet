using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Interfaces;
using Microsoft.Extensions.Logging;

namespace CuidapetApp.Data.Services.Integraciones
{
    /// <summary>
    /// Simulador de WhatsApp: en lugar de enviar el mensaje lo guarda en la bandeja <see cref="MensajeWhatsApp"/>
    /// (visible en el panel de la clínica) y lo escribe en el log.
    /// </summary>
    public class WhatsAppSimuladoSender : IWhatsAppSender
    {
        private readonly IGenericRepository<MensajeWhatsApp, int> _mensajes;
        private readonly ILogger<WhatsAppSimuladoSender> _logger;

        public WhatsAppSimuladoSender(IGenericRepository<MensajeWhatsApp, int> mensajes, ILogger<WhatsAppSimuladoSender> logger)
        {
            _mensajes = mensajes;
            _logger = logger;
        }

        public async Task EnviarAsync(string telefonoE164, string texto, int? clinicaId = null)
        {
            if (texto.Length > MensajeWhatsApp.TextoMaxLength)
                texto = texto[..MensajeWhatsApp.TextoMaxLength];

            await _mensajes.AddAsync(new MensajeWhatsApp
            {
                ClinicaId = clinicaId,
                Telefono = telefonoE164,
                Texto = texto,
                EnviadoAt = DateTime.UtcNow
            });

            _logger.LogInformation("WhatsApp (simulado) enviado a {Telefono}: {Texto}", telefonoE164, texto);
        }
    }
}
