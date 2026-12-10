
namespace CuidapetApp.Data.Entities.Dtos
{
    public class RenovacionPendienteDto
    {
        public int SuscripcionId { get; set; }

        public string TutorNombre { get; set; } = string.Empty;

        public string MascotaNombre { get; set; } = string.Empty;

        public string Tratamiento { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        public DateOnly FechaReposicion { get; set; }

        public int DiasAtraso { get; set; }
    }
}
