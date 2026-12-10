
using CuidapetApp.Data.Entities.Enums; 

namespace CuidapetApp.Data.Entities
{
    /// <summary>
    /// Registro de contacto realizado por el personal de la clínica
    /// a un tutor cuya suscripción tiene renovación pendiente.
    /// HU-004.
    /// </summary>
    public class Seguimiento
    {
        public const int ObservacionesMaxLength = 500;

        public int Id { get; set; }

        // Suscripción relacionada
        public int SuscripcionId { get; set; }
        public Suscripcion? Suscripcion { get; set; }

        // Usuario que realizó el seguimiento
        public int UsuarioId { get; set; }
        public User? Usuario { get; set; }

        // Información del contacto
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        public MedioContacto MedioContacto { get; set; }

        public ResultadoSeguimiento Resultado { get; set; }

        public string? Observaciones { get; set; }
    }
}
