using System.ComponentModel.DataAnnotations;

namespace CuidapetApp.Data.Entities.Enums
{
    public enum AccionSuscripcion
    {
        [Display(Name = "Receta registrada y suscripción activada")]
        Creada = 1,

        [Display(Name = "Suscripción pausada")]
        Pausada = 2,

        [Display(Name = "Suscripción reanudada")]
        Reanudada = 3,

        [Display(Name = "Suscripción cancelada")]
        Cancelada = 4
    }
}
