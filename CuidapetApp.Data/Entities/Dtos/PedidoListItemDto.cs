using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities.Dtos
{
    public class PedidoListItemDto
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public string TutorNombre { get; set; } = string.Empty;
        public string MascotaNombre { get; set; } = string.Empty;
        public string Producto { get; set; } = string.Empty;
        public string Dosis { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public TipoEntrega TipoEntrega { get; set; }
        public string? DireccionEntrega { get; set; }
        public DateOnly FechaEntrega { get; set; }
        public EstadoPedido Estado { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PagadoAt { get; set; }
        public DateOnly? ProximaReposicion { get; set; }

        public static PedidoListItemDto FromPedido(Pedido p) => new()
        {
            Id = p.Id,
            Numero = p.Numero,
            TutorNombre = p.TutorNombre,
            MascotaNombre = p.MascotaNombre,
            Producto = p.Producto,
            Dosis = p.Dosis,
            Precio = p.Precio,
            TipoEntrega = p.TipoEntrega,
            DireccionEntrega = p.DireccionEntrega,
            FechaEntrega = p.FechaEntrega,
            Estado = p.Estado,
            CreatedAt = p.CreatedAt,
            PagadoAt = p.PagadoAt,
            ProximaReposicion = p.Suscripcion?.FechaReposicion
        };
    }
}
