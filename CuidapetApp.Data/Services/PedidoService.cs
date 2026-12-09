using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Interfaces;
using Microsoft.Extensions.Logging;

namespace CuidapetApp.Data.Services
{
    public class PedidoService : IPedidoService
    {
        private const int MaximoMensajes = 100;
        private const string PedidoNoExiste = "El pedido no existe o no pertenece a su clínica.";

        private readonly IPedidoRepository _pedidoRepository;
        private readonly ICurrentUser _currentUser;
        private readonly ILogger<PedidoService> _logger;

        public PedidoService(IPedidoRepository pedidoRepository, ICurrentUser currentUser, ILogger<PedidoService> logger)
        {
            _pedidoRepository = pedidoRepository;
            _currentUser = currentUser;
            _logger = logger;
        }

        public async Task<PanelPedidosDto> GetPanelAsync()
        {
            if (_currentUser.ClinicaId is not int clinicaId) return new PanelPedidosDto();

            var pedidos = await _pedidoRepository.ListByClinicaAsync(clinicaId);
            var notificaciones = await _pedidoRepository.ListNotificacionesAsync(clinicaId, soloNoLeidas: false);

            return new PanelPedidosDto
            {
                Pedidos = pedidos.Select(PedidoListItemDto.FromPedido).ToList(),
                Notificaciones = notificaciones
                    .OrderBy(n => n.Leida)
                    .ThenByDescending(n => n.CreatedAt)
                    .Select(NotificacionClinicaDto.FromNotificacion)
                    .ToList()
            };
        }

        public async Task<ServiceResponseDto> MarcarDespachadoAsync(int pedidoId)
        {
            if (_currentUser.ClinicaId is not int clinicaId) return ServiceResponseDto.Fail(PedidoNoExiste);

            await CandadoTratamientos.Escritura.WaitAsync();
            try
            {
                var pedido = await _pedidoRepository.GetByClinicaAsync(clinicaId, pedidoId);
                if (pedido is null) return ServiceResponseDto.Fail(PedidoNoExiste);

                if (pedido.Estado != EstadoPedido.Pagado)
                    return ServiceResponseDto.Fail("Solo se pueden despachar pedidos pagados.");

                pedido.Estado = EstadoPedido.Despachado;
                pedido.DespachadoAt = DateTime.UtcNow;
                await _pedidoRepository.SaveChangesAsync();

                _logger.LogInformation("Pedido {Numero} despachado por el usuario {UserId}.", pedido.Numero, _currentUser.UserId);
                return ServiceResponseDto.Ok($"Pedido {pedido.Numero} marcado como despachado.");
            }
            finally
            {
                CandadoTratamientos.Escritura.Release();
            }
        }

        public async Task<ServiceResponseDto> MarcarNotificacionLeidaAsync(int notificacionId)
        {
            if (_currentUser.ClinicaId is not int clinicaId) return ServiceResponseDto.Fail("El aviso no existe.");

            var notificacion = await _pedidoRepository.GetNotificacionAsync(clinicaId, notificacionId);
            if (notificacion is null) return ServiceResponseDto.Fail("El aviso no existe o no pertenece a su clínica.");

            notificacion.Leida = true;
            await _pedidoRepository.SaveChangesAsync();
            return ServiceResponseDto.Ok("Aviso marcado como atendido.");
        }

        public async Task<List<MensajeWhatsApp>> GetMensajesWhatsAppAsync()
        {
            if (_currentUser.ClinicaId is not int clinicaId) return [];
            return await _pedidoRepository.ListMensajesWhatsAppAsync(clinicaId, MaximoMensajes);
        }
    }
}
