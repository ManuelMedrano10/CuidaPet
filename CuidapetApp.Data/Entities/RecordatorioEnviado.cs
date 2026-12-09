using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities
{
    /// <summary>
    /// Registro de cada recordatorio enviado. Permite cumplir la regla de máximo dos recordatorios
    /// (<see cref="TipoRecordatorio.Primero"/> y <see cref="TipoRecordatorio.Segundo"/>) por fecha de reposición.
    /// </summary>
    public class RecordatorioEnviado
    {
        public int Id { get; set; }
        public int SuscripcionId { get; set; }
        public Suscripcion? Suscripcion { get; set; }
        public DateOnly FechaReposicion { get; set; }
        public TipoRecordatorio Tipo { get; set; }
        public DateTime EnviadoAt { get; set; } = DateTime.UtcNow;
    }
}
