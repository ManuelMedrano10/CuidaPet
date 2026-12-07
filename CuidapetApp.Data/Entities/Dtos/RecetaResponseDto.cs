namespace CuidapetApp.Data.Entities.Dtos
{
    public class RecetaResponseDto
    {
        public bool HasError { get; set; }
        public string? Error { get; set; }
        public string? Message { get; set; }
        public Dictionary<string, string> Errores { get; set; } = new();

        /// <summary>La mascota no existe en la clínica (Criterio 3): hay que registrarla primero.</summary>
        public bool MascotaNoRegistrada { get; set; }

        public int MascotaId { get; set; }
        public int SuscripcionId { get; set; }
        public DateOnly? PrimeraReposicion { get; set; }

        public static RecetaResponseDto Fail(string error) => new() { HasError = true, Error = error };

        public static RecetaResponseDto Invalid(Dictionary<string, string> errores) => new()
        {
            HasError = true,
            Error = "Faltan datos o hay datos incorrectos en la receta. Revise los campos marcados.",
            Errores = errores
        };
    }
}
