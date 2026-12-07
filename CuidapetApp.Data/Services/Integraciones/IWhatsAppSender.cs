namespace CuidapetApp.Data.Services.Integraciones
{
    /// <summary>
    /// Envío de mensajes de WhatsApp. Hoy lo implementa <see cref="WhatsAppSimuladoSender"/>;
    /// para producción se agrega una implementación con la API de WhatsApp Business y se cambia el registro.
    /// </summary>
    public interface IWhatsAppSender
    {
        Task EnviarAsync(string telefonoE164, string texto, int? clinicaId = null);
    }
}
