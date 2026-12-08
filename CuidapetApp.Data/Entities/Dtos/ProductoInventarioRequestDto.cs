using System.ComponentModel.DataAnnotations;

namespace CuidapetApp.Data.Entities.Dtos
{
    public class ProductoInventarioRequestDto
    {
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La presentación es obligatoria.")]
        [StringLength(150)]
        public string Presentacion { get; set; } = string.Empty;

        [Range(0, 9999999.99, ErrorMessage = "El precio no puede ser negativo.")]
        public decimal Precio { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "La cantidad disponible no puede ser negativa.")]
        public int CantidadDisponible { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo no puede ser negativo.")]
        public int StockMinimo { get; set; }
    }
}