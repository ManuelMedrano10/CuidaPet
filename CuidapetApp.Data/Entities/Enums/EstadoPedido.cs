using System.ComponentModel.DataAnnotations;

namespace CuidapetApp.Data.Entities.Enums
{
    public enum EstadoPedido
    {
        [Display(Name = "Pendiente de pago")]
        PendientePago = 1,

        [Display(Name = "Pagado")]
        Pagado = 2,

        [Display(Name = "Despachado")]
        Despachado = 3
    }
}
