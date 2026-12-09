using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CuidapetApp.Data.Repositories
{
    public class PedidoRepository : GenericRepository<Pedido, int>, IPedidoRepository
    {
        public PedidoRepository(CuidapetContext context) : base(context)
        {
        }

        public async Task<Pedido?> GetCompletoAsync(int id)
        {
            return await _context.Pedidos
                .Include(p => p.EnlaceRenovacion)
                .Include(p => p.Suscripcion!)
                    .ThenInclude(s => s.Mascota!)
                        .ThenInclude(m => m.Tutor!)
                            .ThenInclude(t => t.Clinica)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Pedido?> GetPendienteByEnlaceAsync(int enlaceRenovacionId)
        {
            return await _context.Pedidos
                .FirstOrDefaultAsync(p => p.EnlaceRenovacionId == enlaceRenovacionId
                                          && p.Estado == EstadoPedido.PendientePago);
        }

        public async Task<Pedido?> GetByClinicaAsync(int clinicaId, int id)
        {
            return await _context.Pedidos.FirstOrDefaultAsync(p => p.Id == id && p.ClinicaId == clinicaId);
        }

        public async Task<List<Pedido>> ListByClinicaAsync(int clinicaId)
        {
            return await _context.Pedidos
                .AsNoTracking()
                .Include(p => p.Suscripcion)
                .Where(p => p.ClinicaId == clinicaId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> CountAsync() => await _context.Pedidos.CountAsync();

        public async Task<Pago?> GetPagoByReferenciaAsync(string referencia)
        {
            return await _context.Pagos.FirstOrDefaultAsync(p => p.Referencia == referencia);
        }

        public void AddPedido(Pedido pedido) => _context.Pedidos.Add(pedido);

        public void AddPago(Pago pago) => _context.Pagos.Add(pago);

        public async Task<List<NotificacionClinica>> ListNotificacionesAsync(int clinicaId, bool soloNoLeidas)
        {
            return await _context.NotificacionesClinica
                .AsNoTracking()
                .Include(n => n.Suscripcion!)
                    .ThenInclude(s => s.Mascota!)
                        .ThenInclude(m => m.Tutor)
                .Where(n => n.ClinicaId == clinicaId && (!soloNoLeidas || !n.Leida))
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<NotificacionClinica?> GetNotificacionAsync(int clinicaId, int id)
        {
            return await _context.NotificacionesClinica
                .FirstOrDefaultAsync(n => n.Id == id && n.ClinicaId == clinicaId);
        }

        public void AddNotificacion(NotificacionClinica notificacion) => _context.NotificacionesClinica.Add(notificacion);

        public async Task<List<MensajeWhatsApp>> ListMensajesWhatsAppAsync(int clinicaId, int maximo)
        {
            return await _context.MensajesWhatsApp
                .AsNoTracking()
                .Where(m => m.ClinicaId == clinicaId)
                .OrderByDescending(m => m.EnviadoAt)
                .ThenByDescending(m => m.Id)
                .Take(maximo)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
