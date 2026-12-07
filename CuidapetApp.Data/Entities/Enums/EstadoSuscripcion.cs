using System.ComponentModel.DataAnnotations;

namespace CuidapetApp.Data.Entities.Enums
{
    public enum EstadoSuscripcion
    {
        [Display(Name = "Activa")]
        Activa = 1,

        /// <summary>Temporalmente detenida: no se envían recordatorios ni se aceptan renovaciones.</summary>
        [Display(Name = "Pausada")]
        Pausada = 2,

        /// <summary>Terminada de forma definitiva.</summary>
        [Display(Name = "Cancelada")]
        Cancelada = 3
    }
}
