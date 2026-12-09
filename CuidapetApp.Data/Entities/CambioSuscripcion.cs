using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities
{
    /// <summary>Historial de cambios de una receta y su suscripción: qué se hizo, quién y cuándo (regla de negocio HU-003).</summary>
    public class CambioSuscripcion
    {
        public const int MotivoMaxLength = 300;

        public int Id { get; set; }
        public int SuscripcionId { get; set; }
        public Suscripcion? Suscripcion { get; set; }
        public AccionSuscripcion Accion { get; set; }
        public int UserId { get; set; }
        public User? Usuario { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public string? Motivo { get; set; }
    }
}
