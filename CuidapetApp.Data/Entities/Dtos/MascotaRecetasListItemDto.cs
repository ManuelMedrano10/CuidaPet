using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities.Dtos
{
    /// <summary>Mascota de la clínica con el resumen de sus suscripciones, para elegir a quién recetar.</summary>
    public class MascotaRecetasListItemDto
    {
        public int MascotaId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public EspecieMascota Especie { get; set; }
        public int TutorId { get; set; }
        public string TutorNombre { get; set; } = string.Empty;
        public string TutorTelefono { get; set; } = string.Empty;
        public int SuscripcionesActivas { get; set; }
        public int SuscripcionesPausadas { get; set; }

        public static MascotaRecetasListItemDto FromMascota(Mascota m) => new()
        {
            MascotaId = m.Id,
            Nombre = m.Nombre,
            Especie = m.Especie,
            TutorId = m.TutorId,
            TutorNombre = m.Tutor?.Nombre ?? string.Empty,
            TutorTelefono = m.Tutor?.TelefonoWhatsApp ?? string.Empty,
            SuscripcionesActivas = m.Suscripciones.Count(s => s.Estado == EstadoSuscripcion.Activa),
            SuscripcionesPausadas = m.Suscripciones.Count(s => s.Estado == EstadoSuscripcion.Pausada)
        };
    }
}
