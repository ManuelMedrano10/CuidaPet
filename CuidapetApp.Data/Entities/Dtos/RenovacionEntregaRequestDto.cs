using System.ComponentModel.DataAnnotations;
using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities.Dtos
{
    /// <summary>Datos de entrega que elige el tutor antes de pagar (RF-03).</summary>
    public class RenovacionEntregaRequestDto
    {
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "Elija si desea recibirlo a domicilio o retirarlo en la clínica.")]
        [Display(Name = "Tipo de entrega")]
        public TipoEntrega? TipoEntrega { get; set; }

        [Display(Name = "Dirección de entrega")]
        [StringLength(Pedido.DireccionMaxLength, ErrorMessage = "La dirección no puede superar los {1} caracteres.")]
        public string? DireccionEntrega { get; set; }

        [Required(ErrorMessage = "Elija la fecha deseada.")]
        [Display(Name = "Fecha deseada")]
        [DataType(DataType.Date)]
        public DateOnly? FechaEntrega { get; set; }
    }
}
