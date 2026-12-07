using CuidapetApp.Data.Entities.Enums;

namespace CuidapetApp.Data.Entities.Dtos
{
    public class RenovacionResponseDto
    {
        public bool HasError { get; set; }
        public string? Error { get; set; }
        public Dictionary<string, string> Errores { get; set; } = new();

        /// <summary>El enlace ya no se puede usar (Criterio 5): se debe mostrar el contacto de la clínica.</summary>
        public bool EnlaceNoDisponible { get; set; }

        /// <summary>El pago fue rechazado (Criterio 3): se puede reintentar con el mismo enlace.</summary>
        public bool PagoRechazado { get; set; }

        public string? Token { get; set; }
        public string? UrlPago { get; set; }

        public string? NumeroPedido { get; set; }
        public string? MascotaNombre { get; set; }
        public string? Producto { get; set; }
        public decimal Monto { get; set; }
        public TipoEntrega? TipoEntrega { get; set; }
        public string? DireccionEntrega { get; set; }
        public DateOnly? FechaEntrega { get; set; }
        public DateOnly? ProximaReposicion { get; set; }
        public string? ClinicaNombre { get; set; }
        public string? ClinicaTelefono { get; set; }
        public string? ClinicaDireccion { get; set; }

        public static RenovacionResponseDto Fail(string error) => new() { HasError = true, Error = error };

        public static RenovacionResponseDto Invalid(Dictionary<string, string> errores) => new()
        {
            HasError = true,
            Error = "Revise los datos de entrega.",
            Errores = errores
        };

        public static RenovacionResponseDto NoDisponible(string motivo) => new()
        {
            HasError = true,
            EnlaceNoDisponible = true,
            Error = motivo
        };
    }
}
