using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities
{
    /// <summary>
    /// Pedido de reposición generado desde un enlace de renovación.
    /// Guarda una copia de producto, dosis y precio para que el pedido no cambie si luego se edita la suscripción.
    /// </summary>
    public class Pedido
    {
        public const int NumeroMaxLength = 20;
        public const int DireccionMaxLength = 250;

        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public int ClinicaId { get; set; }
        public Clinica? Clinica { get; set; }
        public int SuscripcionId { get; set; }
        public Suscripcion? Suscripcion { get; set; }
        public int EnlaceRenovacionId { get; set; }
        public EnlaceRenovacion? EnlaceRenovacion { get; set; }

        public string MascotaNombre { get; set; } = string.Empty;
        public string TutorNombre { get; set; } = string.Empty;
        public string Producto { get; set; } = string.Empty;
        public string Dosis { get; set; } = string.Empty;
        public decimal Precio { get; set; }

        public TipoEntrega TipoEntrega { get; set; }
        public string? DireccionEntrega { get; set; }
        public DateOnly FechaEntrega { get; set; }

        public EstadoPedido Estado { get; set; } = EstadoPedido.PendientePago;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PagadoAt { get; set; }
        public DateTime? DespachadoAt { get; set; }

        //Navigation Properties
        public List<Pago> Pagos { get; set; } = [];
    }
}
