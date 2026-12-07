namespace CuidapetApp.Data.Entities
{
    /// <summary>
    /// Receta de un tratamiento continuo registrada por un médico veterinario (HU-003).
    /// Al guardarla se crea su <see cref="Suscripcion"/> (una por receta), que es la que usa la HU-001
    /// para los recordatorios y renovaciones.
    /// </summary>
    public class Receta
    {
        public const int TratamientoMaxLength = Suscripcion.TratamientoMaxLength;
        public const int ProductoMaxLength = Suscripcion.ProductoMaxLength;
        public const int UnidadMaxLength = 30;
        public const int IndicacionesMaxLength = 500;

        public int Id { get; set; }
        public int MascotaId { get; set; }
        public Mascota? Mascota { get; set; }

        /// <summary>Médico veterinario que registró la receta (RF-02).</summary>
        public int VeterinarioId { get; set; }
        public User? Veterinario { get; set; }

        public string Tratamiento { get; set; } = string.Empty;
        public string Producto { get; set; } = string.Empty;

        /// <summary>Cantidad que se administra en cada toma (por ejemplo 2 tabletas).</summary>
        public decimal DosisCantidad { get; set; }
        public string Unidad { get; set; } = string.Empty;

        /// <summary>Cada cuántas horas se administra la dosis (24 = una vez al día).</summary>
        public int FrecuenciaHoras { get; set; }

        /// <summary>Unidades que trae cada entrega (por ejemplo una caja de 60 tabletas).</summary>
        public decimal CantidadPorEntrega { get; set; }

        /// <summary>Duración total del tratamiento en días.</summary>
        public int DuracionDias { get; set; }

        public DateOnly FechaInicio { get; set; }

        /// <summary>Días que alcanza cada entrega, calculados con la dosis, la frecuencia y la cantidad (RF-04).</summary>
        public int DiasPorEntrega { get; set; }
        public DateOnly PrimeraReposicion { get; set; }

        public decimal PrecioPorEntrega { get; set; }
        public string? Indicaciones { get; set; }

        //Auditoría
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CreatedByUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedByUserId { get; set; }

        public DateOnly FechaFin => FechaInicio.AddDays(DuracionDias);

        //Navigation Properties
        public Suscripcion? Suscripcion { get; set; }
    }
}
