using CuidapetApp.Data.Entities;

namespace CuidapetApp.Data.Interfaces
{
    public interface IPedidoRepository : IGenericRepository<Pedido, int>
    {
        /// <summary>Pedido con su enlace y la suscripción completa (mascota, tutor y clínica).</summary>
        Task<Pedido?> GetCompletoAsync(int id);
        Task<Pedido?> GetPendienteByEnlaceAsync(int enlaceRenovacionId);
        Task<Pedido?> GetByClinicaAsync(int clinicaId, int id);
        Task<List<Pedido>> ListByClinicaAsync(int clinicaId);
        Task<int> CountAsync();
        Task<Pago?> GetPagoByReferenciaAsync(string referencia);
        void AddPedido(Pedido pedido);
        void AddPago(Pago pago);

        Task<List<NotificacionClinica>> ListNotificacionesAsync(int clinicaId, bool soloNoLeidas);
        Task<NotificacionClinica?> GetNotificacionAsync(int clinicaId, int id);
        void AddNotificacion(NotificacionClinica notificacion);

        Task<List<MensajeWhatsApp>> ListMensajesWhatsAppAsync(int clinicaId, int maximo);
        Task SaveChangesAsync();
    }
}
