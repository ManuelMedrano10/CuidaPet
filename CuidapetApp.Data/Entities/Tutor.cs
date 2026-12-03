namespace CuidapetApp.Data.Entities
{
    public class Tutor
    {
        //Constantes de validación
        public const int NombreMaxLength = 150;
        public const int EmailMaxLength = 150;
        public const int TelefonoMaxLength = 16; // "+" y hasta 15 dígitos (E.164)

        //Propiedades
        public int Id { get; set; }
        public int ClinicaId { get; set; }
        public Clinica? Clinica { get; set; }
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Se guarda normalizado en formato internacional E.164 (por ejemplo, +18095551234),
        /// que es el que exige WhatsApp y el que permite detectar duplicados sin importar cómo se escribió.
        /// </summary>
        public string TelefonoWhatsApp { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        //Navigation Properties
        public List<Mascota> Mascotas { get; set; } = [];
    }
}
