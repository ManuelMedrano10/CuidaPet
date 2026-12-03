namespace CuidapetApp.Data.Entities.Dtos
{
    public class TutorListItemDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string TelefonoWhatsApp { get; set; } = string.Empty;
        public string? Email { get; set; }
        public int TotalMascotas { get; set; }
        public DateTime CreatedAt { get; set; }

        public static TutorListItemDto FromTutor(Tutor tutor) => new()
        {
            Id = tutor.Id,
            Nombre = tutor.Nombre,
            TelefonoWhatsApp = tutor.TelefonoWhatsApp,
            Email = tutor.Email,
            TotalMascotas = tutor.Mascotas.Count,
            CreatedAt = tutor.CreatedAt
        };
    }
}
