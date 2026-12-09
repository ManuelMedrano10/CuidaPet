using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities.Dtos
{
    public class MovimientoInventarioItemDto
    {
        public int Id { get; set; }
        public TipoMovimientoInventario Tipo { get; set; }
        public int CantidadDelta { get; set; }
        public int StockResultante { get; set; }
        public string? Motivo { get; set; }
        public int? UserId { get; set; }
        public string? UsuarioNombre { get; set; }
        public string? PedidoReferencia { get; set; }
        public DateTime Fecha { get; set; }
    }
}