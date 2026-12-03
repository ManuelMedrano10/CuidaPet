using CuidapetApp.Data.Entities;

namespace CuidapetApp.Data.Services
{
    public static class TelefonoWhatsApp
    {
        private static readonly string[] PrefijosDominicanos = ["809", "829", "849"];
        private const int DigitosMinimosInternacional = 8;
        private const int DigitosMaximosInternacional = Tutor.TelefonoMaxLength - 1;

        public const string FormatoEsperado =
            "Use un número dominicano (809, 829 o 849) o uno internacional que empiece con + y el código de país.";
        /// <summary>
        /// Acepta:
        /// - Números dominicanos de 10 dígitos (809/829/849), con o sin el 1 delante.
        /// - Números internacionales que empiecen con "+" seguidos de 8 a 15 dígitos.
        /// Se permiten espacios, guiones, puntos y paréntesis como separadores.
        /// </summary>
        public static bool TryNormalizar(string? valor, out string telefono)
        {
            telefono = string.Empty;
            if (string.IsNullOrWhiteSpace(valor)) 
                return false;

            var texto = valor.Trim();
            var esInternacional = texto.StartsWith('+');
            var cuerpo = esInternacional ? texto[1..] : texto;

            if (cuerpo.Any(c => !char.IsAsciiDigit(c) && c is not (' ' or '-' or '.' or '(' or ')')))
                return false;

            var digitos = SoloDigitos(cuerpo);

            if (esInternacional)
            {
                if (digitos.Length < DigitosMinimosInternacional || digitos.Length > DigitosMaximosInternacional)
                    return false;

                if (digitos[0] == '0') 
                    return false;

                if (digitos[0] == '1' && digitos.Length != 11) 
                    return false;

                telefono = "+" + digitos;

                return true;
            }

            if (digitos.Length == 11 && digitos[0] == '1')
                digitos = digitos[1..];

            if (digitos.Length == 10 && PrefijosDominicanos.Contains(digitos[..3]))
            {
                telefono = "+1" + digitos;
                return true;
            }

            return false;
        }

        public static string SoloDigitos(string? valor) => new((valor ?? string.Empty).Where(char.IsAsciiDigit).ToArray());
    }
}
