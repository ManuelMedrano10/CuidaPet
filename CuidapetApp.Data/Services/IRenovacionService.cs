using CuidapetApp.Data.Entities.Dtos;

namespace CuidapetApp.Data.Services
{
    /// <summary>Flujo público que sigue el tutor desde el enlace de WhatsApp (no requiere iniciar sesión).</summary>
    public interface IRenovacionService
    {
        /// <summary>RF-02: resumen del pedido. Criterio 5: si el enlace no se puede usar, devuelve el contacto de la clínica.</summary>
        Task<RenovacionResumenDto> GetResumenAsync(string token);

        /// <summary>RF-03 y RF-04: guarda la entrega elegida, deja el pedido pendiente de pago y crea la sesión en la pasarela.</summary>
        Task<RenovacionResponseDto> IniciarPagoAsync(RenovacionEntregaRequestDto dto, string urlRetorno, string urlCancelar);

        /// <summary>RF-04, RF-05 y RF-06: consulta el resultado en la pasarela y confirma (o no) el pedido.</summary>
        Task<RenovacionResponseDto> ConfirmarPagoAsync(string sesionId);
    }
}
