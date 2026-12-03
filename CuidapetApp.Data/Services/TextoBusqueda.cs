using System.Globalization;
using System.Text;

namespace CuidapetApp.Data.Services
{
    public static class TextoBusqueda
    {
        public static string Normalizar(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return string.Empty;

            var descompuesto = valor.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(descompuesto.Length);
            var espacioPrevio = false;

            foreach (var c in descompuesto)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;

                if (char.IsWhiteSpace(c))
                {
                    if (!espacioPrevio) sb.Append(' ');
                    espacioPrevio = true;
                    continue;
                }

                sb.Append(c);
                espacioPrevio = false;
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        public static bool PareceTelefono(string valor) =>
            !valor.Any(char.IsLetter) && valor.Count(char.IsAsciiDigit) >= 3;

        public static string LimpiarEspacios(string? valor) =>
            string.Join(' ', (valor ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }
}
