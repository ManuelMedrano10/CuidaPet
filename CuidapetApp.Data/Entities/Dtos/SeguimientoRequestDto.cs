
using CuidapetApp.Data.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace CuidapetApp.Data.Entities.Dtos
{
    public class SeguimientoRequestDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int SuscripcionId { get; set; }

        [Required]
        public MedioContacto MedioContacto { get; set; }

        [Required]
        public ResultadoSeguimiento Resultado { get; set; }

        [StringLength(Seguimiento.ObservacionesMaxLength)]
        public string? Observaciones { get; set; }
    }
}
