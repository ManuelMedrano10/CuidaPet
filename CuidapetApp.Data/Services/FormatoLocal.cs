using System.Globalization;

namespace CuidapetApp.Data.Services
{
    /// <summary>
    /// Formatos dominicanos para los mensajes de WhatsApp. Se fija la cultura porque los recordatorios
    /// se generan en segundo plano, fuera de una petición web que tenga la cultura configurada.
    /// </summary>
    public static class FormatoLocal
    {
        public static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-DO");

        public static string Moneda(decimal monto) => "RD$ " + monto.ToString("N2", Cultura);

        public static string Fecha(DateOnly fecha) => fecha.ToString("dddd d 'de' MMMM 'de' yyyy", Cultura);
    }
}
