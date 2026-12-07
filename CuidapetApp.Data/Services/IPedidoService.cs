using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;

namespace CuidapetApp.Data.Services
{
    /// <summary>Panel de la clínica: pedidos de renovación y avisos de seguimiento (RF-05 y RF-08).</summary>
    public interface IPedidoService
    {
        Task<PanelPedidosDto> GetPanelAsync();
        Task<ServiceResponseDto> MarcarDespachadoAsync(int pedidoId);
        Task<ServiceResponseDto> MarcarNotificacionLeidaAsync(int notificacionId);
        Task<List<MensajeWhatsApp>> GetMensajesWhatsAppAsync();
    }
}
