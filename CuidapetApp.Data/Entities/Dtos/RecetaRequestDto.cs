using System.ComponentModel.DataAnnotations;

namespace CuidapetApp.Data.Entities.Dtos
{
    /// <summary>Formulario de nueva receta (RF-01 de la HU-003). Los obligatorios los valida RecetaService.</summary>
    public class RecetaRequestDto
    {
        public int MascotaId { get; set; }

        [Display(Name = "Nombre del tratamiento (opcional)")]
        public string? Tratamiento { get; set; }

        [Display(Name = "Producto")]
        public string? Producto { get; set; }

        [Display(Name = "Dosis por toma")]
        public decimal? DosisCantidad { get; set; }

        [Display(Name = "Unidad")]
        public string? Unidad { get; set; }

        [Display(Name = "Frecuencia")]
        public int? FrecuenciaHoras { get; set; }

        [Display(Name = "Cantidad por entrega")]
        public decimal? CantidadPorEntrega { get; set; }

        [Display(Name = "Duración del tratamiento (días)")]
        public int? DuracionDias { get; set; }

        [Display(Name = "Fecha de inicio")]
        [DataType(DataType.Date)]
        public DateOnly? FechaInicio { get; set; }

        [Display(Name = "Precio por entrega (RD$)")]
        public decimal? PrecioPorEntrega { get; set; }

        [Display(Name = "Indicaciones para el tutor (opcional)")]
        public string? Indicaciones { get; set; }
    }
}
