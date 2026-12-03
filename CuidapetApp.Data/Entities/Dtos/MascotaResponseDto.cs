namespace CuidapetApp.Data.Entities.Dtos
{
    public class MascotaResponseDto
    {
        public bool HasError { get; set; }
        public string? Error { get; set; }
        public string? Message { get; set; }

        /// <summary>Errores por campo (clave = nombre de la propiedad del DTO).</summary>
        public Dictionary<string, string> Errores { get; set; } = new();

        public int MascotaId { get; set; }
        public int TutorId { get; set; }
        public string Nombre { get; set; } = string.Empty;

        public static MascotaResponseDto Fail(string error) => new()
        {
            HasError = true,
            Error = error
        };

        public static MascotaResponseDto Invalid(Dictionary<string, string> errores) => new()
        {
            HasError = true,
            Error = "Revise los campos marcados antes de guardar.",
            Errores = errores
        };

        public static MascotaResponseDto FromMascota(Mascota mascota, string? message = null) => new()
        {
            Message = message,
            MascotaId = mascota.Id,
            TutorId = mascota.TutorId,
            Nombre = mascota.Nombre
        };
    }
}
