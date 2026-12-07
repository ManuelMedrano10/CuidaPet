namespace CuidapetApp.Data.Services.Integraciones
{
    /// <summary>
    /// Pasarela de pago con tarjeta (Azul / CardNET).
    /// Cuidapet nunca recibe ni guarda datos de tarjeta: crea una sesión de pago, envía al cliente a la página
    /// de la pasarela y, al volver, consulta el resultado directamente a la pasarela (no confía en la URL).
    /// </summary>
    public interface IPasarelaPago
    {
        SesionPago CrearSesion(SolicitudPago solicitud);
        SesionPago? ObtenerSesion(string sesionId);

        /// <summary>Resultado de la sesión, o null si el cliente todavía no ha pagado.</summary>
        ResultadoPago? ConsultarResultado(string sesionId);
    }

    public class SolicitudPago
    {
        public int PedidoId { get; set; }
        public string NumeroPedido { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public string Comercio { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        /// <summary>URL de Cuidapet a la que la pasarela devuelve al cliente (se le agrega ?sesion=...).</summary>
        public string UrlRetorno { get; set; } = string.Empty;

        /// <summary>URL a la que vuelve el cliente si cancela el pago.</summary>
        public string UrlCancelar { get; set; } = string.Empty;
    }

    public class SesionPago
    {
        public string Id { get; set; } = string.Empty;
        public int PedidoId { get; set; }
        public string NumeroPedido { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public string Comercio { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string UrlRetorno { get; set; } = string.Empty;
        public string UrlCancelar { get; set; } = string.Empty;

        /// <summary>Página de la pasarela donde el cliente escribe su tarjeta.</summary>
        public string UrlPago { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ResultadoPago? Resultado { get; set; }

        public string UrlRetornoConSesion =>
            UrlRetorno + (UrlRetorno.Contains('?') ? "&" : "?") + "sesion=" + Uri.EscapeDataString(Id);
    }

    public class ResultadoPago
    {
        public bool Aprobado { get; set; }
        public string? CodigoAutorizacion { get; set; }
        public string? Mensaje { get; set; }
    }
}
