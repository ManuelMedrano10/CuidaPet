using System.ComponentModel.DataAnnotations;

namespace CuidapetApp.Data.Entities.Dtos
{
    public class MovimientoInventarioRequestDto
    {
        [Required]
        public int ProductoInventarioId { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [StringLength(250)]
        public string? Motivo { get; set; }
    }
}