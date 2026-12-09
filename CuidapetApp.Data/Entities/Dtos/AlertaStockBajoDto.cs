namespace CuidapetApp.Data.Entities.Dtos
{
    public class AlertaStockBajoDto
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Presentacion { get; set; } = string.Empty;
        public int CantidadDisponible { get; set; }
        public int StockMinimo { get; set; }
    }
}