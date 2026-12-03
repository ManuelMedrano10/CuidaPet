using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities
{
    public class Mascota
    {
        //Constants
        public const int NombreMaxLength = 60;
        public const int RazaMaxLength = 60;
        public const double PesoMinimoKg = 0.01;
        public const double PesoMaximoKg = 300;
        public const int EdadMaximaAnios = 50;

        //Properties
        public int Id { get; set; }
        public int TutorId { get; set; }
        public Tutor? Tutor { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public EspecieMascota Especie { get; set; }
        public string? Raza { get; set; }
        public DateOnly? FechaNacimiento { get; set; }
        public decimal? PesoKg { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        //Navigation Properties
        public List<Suscripcion> Suscripciones { get; set; } = [];
    }
}
