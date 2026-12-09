namespace CuidapetApp.Data.Entities
{
    /// <summary>
    /// Enlace único que se envía por WhatsApp para renovar una suscripción en una fecha de reposición concreta.
    /// Se usa una sola vez: al aprobarse el pago queda marcado con <see cref="UsadoAt"/>.
    /// </summary>
    public class EnlaceRenovacion
    {
        public const int TokenMaxLength = 64;

        public int Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public int SuscripcionId { get; set; }
        public Suscripcion? Suscripcion { get; set; }

        /// <summary>Fecha de reposición que este enlace renueva.</summary>
        public DateOnly FechaReposicion { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UsadoAt { get; set; }

        public bool Usado => UsadoAt is not null;
    }
}
