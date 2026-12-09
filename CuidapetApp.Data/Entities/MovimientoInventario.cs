using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities
{
    public class MovimientoInventario
    {
        public int Id { get; set; }
        public int ProductoInventarioId { get; set; }
        public ProductoInventario? ProductoInventario { get; set; }
        public int ClinicaId { get; set; }
        public TipoMovimientoInventario Tipo { get; set; }
        public int CantidadDelta { get; set; }
        public int StockResultante { get; set; }
        public string? Motivo { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        public string? PedidoReferencia { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
    }
}