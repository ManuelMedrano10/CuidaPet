using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities.Dtos
{
    public class MascotaListItemDto
    {
        public int Id { get; set; }
        public int TutorId { get; set; }
        public string TutorNombre { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public EspecieMascota Especie { get; set; }
        public string EspecieNombre { get; set; } = string.Empty;
        public string? Raza { get; set; }
        public DateOnly? FechaNacimiento { get; set; }
        public decimal? PesoKg { get; set; }
        public int SuscripcionesActivas { get; set; }

        public static MascotaListItemDto FromMascota(Mascota mascota, DateTime ahora) => new()
        {
            Id = mascota.Id,
            TutorId = mascota.TutorId,
            TutorNombre = mascota.Tutor?.Nombre ?? string.Empty,
            Nombre = mascota.Nombre,
            Especie = mascota.Especie,
            EspecieNombre = mascota.Especie.ToString(),
            Raza = mascota.Raza,
            FechaNacimiento = mascota.FechaNacimiento,
            PesoKg = mascota.PesoKg,
            SuscripcionesActivas = mascota.Suscripciones.Count(s => s.Vigente(ahora))
        };
    }
}
