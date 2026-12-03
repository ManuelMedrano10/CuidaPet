namespace CuidapetApp.Data.Entities.Dtos
{
    public class TutorResponseDto
    {
        public bool HasError { get; set; }
        public string? Error { get; set; }
        public string? Message { get; set; }
        public Dictionary<string, string> Errores { get; set; } = new();

        public int TutorId { get; set; }
        public string Nombre { get; set; } = string.Empty;

        public static TutorResponseDto Fail(string error) => new()
        {
            HasError = true,
            Error = error
        };

        public static TutorResponseDto Fail(string campo, string error) => new()
        {
            HasError = true,
            Error = error,
            Errores = new() { [campo] = error }
        };

        public static TutorResponseDto Invalid(Dictionary<string, string> errores) => new()
        {
            HasError = true,
            Error = "Revise los campos marcados antes de guardar.",
            Errores = errores
        };

        public static TutorResponseDto FromTutor(Tutor tutor, string? message = null) => new()
        {
            Message = message,
            TutorId = tutor.Id,
            Nombre = tutor.Nombre
        };
    }
}
