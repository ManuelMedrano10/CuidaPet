using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities
{
    /// <summary>Aviso que aparece en el panel de la clínica (pedido pagado o renovación pendiente).</summary>
    public class NotificacionClinica
    {
        public const int MensajeMaxLength = 500;

        public int Id { get; set; }
        public int ClinicaId { get; set; }
        public Clinica? Clinica { get; set; }
        public int SuscripcionId { get; set; }
        public Suscripcion? Suscripcion { get; set; }
        public int? PedidoId { get; set; }
        public Pedido? Pedido { get; set; }
        public TipoNotificacionClinica Tipo { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public bool Leida { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
