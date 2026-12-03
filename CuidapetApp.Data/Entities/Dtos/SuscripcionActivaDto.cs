namespace CuidapetApp.Data.Entities.Dtos
{
    public class SuscripcionActivaDto
    {
        public int Id { get; set; }
        public int MascotaId { get; set; }
        public string MascotaNombre { get; set; } = string.Empty;
        public string Tratamiento { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        public static SuscripcionActivaDto FromSuscripcion(Suscripcion suscripcion, string mascotaNombre) => new()
        {
            Id = suscripcion.Id,
            MascotaId = suscripcion.MascotaId,
            MascotaNombre = mascotaNombre,
            Tratamiento = suscripcion.Tratamiento,
            FechaInicio = suscripcion.FechaInicio,
            FechaFin = suscripcion.FechaFin
        };
    }
}
