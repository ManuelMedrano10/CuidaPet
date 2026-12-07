using System.ComponentModel.DataAnnotations;

namespace CuidapetApp.Data.Entities.Enums
{
    public enum TipoEntrega
    {
        [Display(Name = "Entrega a domicilio")]
        Domicilio = 1,

        [Display(Name = "Retiro en la clínica")]
        RetiroClinica = 2
    }
}
