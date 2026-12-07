using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CuidapetApp.Web.Common
{
    public static class EnumExtensions
    {
        /// <summary>Texto del atributo [Display(Name = ...)] del valor, o su nombre si no lo tiene.</summary>
        public static string Texto(this Enum valor) =>
            valor.GetType().GetMember(valor.ToString()).FirstOrDefault()?
                .GetCustomAttribute<DisplayAttribute>()?.GetName() ?? valor.ToString();
    }
}
