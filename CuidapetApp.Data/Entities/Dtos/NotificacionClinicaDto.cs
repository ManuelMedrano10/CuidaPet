using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities.Dtos
{
    public class NotificacionClinicaDto
    {
        public int Id { get; set; }
        public TipoNotificacionClinica Tipo { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public bool Leida { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? TutorId { get; set; }
        public string? TutorNombre { get; set; }
        public string? TutorTelefono { get; set; }

        public static NotificacionClinicaDto FromNotificacion(NotificacionClinica n) => new()
        {
            Id = n.Id,
            Tipo = n.Tipo,
            Mensaje = n.Mensaje,
            Leida = n.Leida,
            CreatedAt = n.CreatedAt,
            TutorId = n.Suscripcion?.Mascota?.Tutor?.Id,
            TutorNombre = n.Suscripcion?.Mascota?.Tutor?.Nombre,
            TutorTelefono = n.Suscripcion?.Mascota?.Tutor?.TelefonoWhatsApp
        };
    }
}
