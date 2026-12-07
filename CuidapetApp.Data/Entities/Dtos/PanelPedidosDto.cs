namespace CuidapetApp.Data.Entities.Dtos
{
    public class PanelPedidosDto
    {
        public List<PedidoListItemDto> Pedidos { get; set; } = [];
        public List<NotificacionClinicaDto> Notificaciones { get; set; } = [];
    }
}
