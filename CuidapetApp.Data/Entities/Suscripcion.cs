using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities
{
    /// <summary>
    /// Suscripción de una mascota a un tratamiento continuo.
    /// La crea el veterinario a partir de una receta (fuera del alcance de la HU-001); mientras esté
    /// <see cref="Vigente"/> la receta se considera activa y el tutor puede renovarla desde WhatsApp.
    /// No copia el teléfono del tutor: al enviar un recordatorio se lee el número vigente del tutor,
    /// así cualquier corrección se aplica de inmediato a los próximos envíos.
    /// </summary>
    public class Suscripcion
    {
        public const int TratamientoMaxLength = 150;
        public const int ProductoMaxLength = 150;
        public const int DosisMaxLength = 150;

        public int Id { get; set; }
        public int MascotaId { get; set; }
        public Mascota? Mascota { get; set; }
        public string Tratamiento { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        /// <summary>Activa, pausada o cancelada (HU-003). Solo las activas reciben recordatorios y se pueden renovar.</summary>
        public EstadoSuscripcion Estado { get; set; } = EstadoSuscripcion.Activa;

        /// <summary>Atajo de lectura: la suscripción está activa (ni pausada ni cancelada). No se guarda en la base.</summary>
        public bool Activa => Estado == EstadoSuscripcion.Activa;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedByUserId { get; set; }

        /// <summary>Receta que originó la suscripción (HU-003).</summary>
        public int? RecetaId { get; set; }
        public Receta? Receta { get; set; }

        //HU-001: datos del pedido de reposición
        public string Producto { get; set; } = string.Empty;
        public string Dosis { get; set; } = string.Empty;
        public decimal Precio { get; set; }

        /// <summary>Cada cuántos días se repone el tratamiento.</summary>
        public int FrecuenciaDias { get; set; } = 30;

        /// <summary>Próxima fecha en la que el tutor debe reponer el tratamiento.</summary>
        public DateOnly FechaReposicion { get; set; }

        /// <summary>El tutor no renovó dentro de los días de gracia; la clínica debe darle seguimiento.</summary>
        public bool RenovacionPendiente { get; set; }

        //Navigation Properties
        public List<EnlaceRenovacion> Enlaces { get; set; } = [];
        public List<RecordatorioEnviado> Recordatorios { get; set; } = [];
        public List<CambioSuscripcion> Cambios { get; set; } = [];

        public bool Vigente(DateTime ahora) =>
            Activa && FechaInicio <= ahora && (FechaFin is null || ahora < FechaFin);
    }
}
