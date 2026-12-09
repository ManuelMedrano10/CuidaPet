using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace CuidapetApp.Data.Services.Integraciones
{
    /// <summary>
    /// Simulador de la página de pago de Azul / CardNET.
    /// En producción esta página vive en el dominio de la pasarela; aquí la sirve PasarelaSimuladaController
    /// solo para la demo. Los datos de tarjeta se validan en memoria y se descartan: nunca se guardan ni se registran.
    /// Tarjetas de prueba:
    ///  - 4000 0000 0000 0002 → rechazada (fondos insuficientes)
    ///  - Cualquier otra tarjeta válida (por ejemplo 4111 1111 1111 1111) con fecha futura → aprobada
    /// Debe registrarse como Singleton: las sesiones se guardan en memoria.
    /// </summary>
    public class AzulCardNetSimulada : IPasarelaPago
    {
        public const string TarjetaRechazada = "4000000000000002";
        public const string TarjetaAprobada = "4111111111111111";

        private readonly ConcurrentDictionary<string, SesionPago> _sesiones = new();

        public SesionPago CrearSesion(SolicitudPago solicitud)
        {
            var id = "AZ-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(12));

            var sesion = new SesionPago
            {
                Id = id,
                PedidoId = solicitud.PedidoId,
                NumeroPedido = solicitud.NumeroPedido,
                Monto = solicitud.Monto,
                Comercio = solicitud.Comercio,
                Descripcion = solicitud.Descripcion,
                UrlRetorno = solicitud.UrlRetorno,
                UrlCancelar = solicitud.UrlCancelar,
                UrlPago = "/pasarela-azul/" + id,
                CreatedAt = DateTime.UtcNow
            };

            _sesiones[id] = sesion;
            return sesion;
        }

        public SesionPago? ObtenerSesion(string sesionId) =>
            string.IsNullOrWhiteSpace(sesionId) ? null : _sesiones.GetValueOrDefault(sesionId);

        public ResultadoPago? ConsultarResultado(string sesionId) => ObtenerSesion(sesionId)?.Resultado;

        /// <summary>
        /// Procesa la tarjeta escrita en la página simulada de la pasarela.
        /// Devuelve null si los datos tienen errores de formato (el cliente debe corregirlos).
        /// </summary>
        public ResultadoPago? Procesar(string sesionId, string? numeroTarjeta, string? vencimiento, string? cvv,
            DateOnly hoy, out string? errorFormato)
        {
            errorFormato = null;
            var sesion = ObtenerSesion(sesionId);
            if (sesion is null)
            {
                errorFormato = "La sesión de pago no existe o expiró.";
                return null;
            }

            if (sesion.Resultado is { Aprobado: true })
                return sesion.Resultado;

            var numero = TelefonoWhatsApp.SoloDigitos(numeroTarjeta);
            if (numero.Length is < 13 or > 19 || !LuhnValido(numero))
            {
                errorFormato = "El número de tarjeta no es válido.";
                return null;
            }

            if (!TryLeerVencimiento(vencimiento, out var ultimoDiaValido) || ultimoDiaValido < hoy)
            {
                errorFormato = "La fecha de vencimiento no es válida o la tarjeta está vencida (use MM/AA).";
                return null;
            }

            var codigo = TelefonoWhatsApp.SoloDigitos(cvv);
            if (codigo.Length is < 3 or > 4 || codigo.Length != (cvv ?? string.Empty).Trim().Length)
            {
                errorFormato = "El código de seguridad (CVV) no es válido.";
                return null;
            }

            var resultado = numero == TarjetaRechazada
                ? new ResultadoPago { Aprobado = false, Mensaje = "Transacción declinada por el banco emisor: fondos insuficientes." }
                : new ResultadoPago
                {
                    Aprobado = true,
                    CodigoAutorizacion = RandomNumberGenerator.GetInt32(100000, 999999).ToString(),
                    Mensaje = "Transacción aprobada."
                };

            sesion.Resultado = resultado;
            return resultado;
        }

        private static bool LuhnValido(string digitos)
        {
            var suma = 0;
            var doble = false;
            for (var i = digitos.Length - 1; i >= 0; i--)
            {
                var d = digitos[i] - '0';
                if (doble)
                {
                    d *= 2;
                    if (d > 9) d -= 9;
                }
                suma += d;
                doble = !doble;
            }
            return suma % 10 == 0;
        }

        private static bool TryLeerVencimiento(string? valor, out DateOnly ultimoDiaValido)
        {
            ultimoDiaValido = default;
            var partes = (valor ?? string.Empty).Trim().Split('/');
            if (partes.Length != 2
                || !int.TryParse(partes[0], out var mes) || mes is < 1 or > 12
                || !int.TryParse(partes[1], out var anio) || partes[1].Length != 2)
                return false;

            var inicioMes = new DateOnly(2000 + anio, mes, 1);
            ultimoDiaValido = inicioMes.AddMonths(1).AddDays(-1);
            return true;
        }
    }
}
