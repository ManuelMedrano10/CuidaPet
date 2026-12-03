namespace CuidapetApp.Data.Entities.Dtos
{
    public class TutorPerfilDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string TelefonoWhatsApp { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<MascotaListItemDto> Mascotas { get; set; } = [];
        public List<SuscripcionActivaDto> SuscripcionesActivas { get; set; } = [];

        public bool TieneMascotas => Mascotas.Count > 0;
        public bool TieneSuscripcionesActivas => SuscripcionesActivas.Count > 0;

        public static TutorPerfilDto FromTutor(Tutor tutor, DateTime ahora) => new()
        {
            Id = tutor.Id,
            Nombre = tutor.Nombre,
            TelefonoWhatsApp = tutor.TelefonoWhatsApp,
            Email = tutor.Email,
            CreatedAt = tutor.CreatedAt,
            UpdatedAt = tutor.UpdatedAt,
            Mascotas = tutor.Mascotas
                .OrderBy(m => m.Nombre, StringComparer.CurrentCultureIgnoreCase)
                .Select(m => MascotaListItemDto.FromMascota(m, ahora))
                .ToList(),
            SuscripcionesActivas = tutor.Mascotas
                .SelectMany(m => m.Suscripciones
                    .Where(s => s.Vigente(ahora))
                    .Select(s => SuscripcionActivaDto.FromSuscripcion(s, m.Nombre)))
                .OrderBy(s => s.MascotaNombre, StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(s => s.FechaInicio)
                .ToList()
        };
    }
}
