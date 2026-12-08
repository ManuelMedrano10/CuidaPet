namespace CuidapetApp.Data.Entities
{
    public class ProductoInventario
    {
        public int Id { get; set; }
        public int ClinicaId { get; set; }
        public Clinica? Clinica { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Presentacion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int CantidadDisponible { get; set; }
        public int StockMinimo { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool TieneStockBajo => CantidadDisponible <= StockMinimo;
        public ICollection<MovimientoInventario> Movimientos { get; set; } = [];
    }
}