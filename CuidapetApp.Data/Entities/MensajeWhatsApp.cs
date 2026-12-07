namespace CuidapetApp.Data.Entities
{
    /// <summary>
    /// Mensaje enviado por el simulador de WhatsApp. Sirve como bandeja de salida para la demo;
    /// al conectar la API real de WhatsApp Business se puede seguir usando como bitácora.
    /// </summary>
    public class MensajeWhatsApp
    {
        public const int TextoMaxLength = 1000;

        public int Id { get; set; }
        public int? ClinicaId { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
        public DateTime EnviadoAt { get; set; } = DateTime.UtcNow;
    }
}
