
using CuidapetApp.Data.Entities.Dtos;

namespace CuidapetApp.Data.Interfaces
{
    public interface ISeguimientoService
    {
        // Listar renovaciones pendientes con filtros opcionales.
        Task<List<RenovacionPendienteDto>> GetPendientesAsync(
            int? diasMinimos = null,
            int? diasMaximos = null);

        // Registrar el contacto realizado al tutor.
        Task<SeguimientoResponseDto> RegistrarAsync(
            SeguimientoRequestDto dto);

        // Consultar el historial de contactos.
        Task<List<SeguimientoHistorialDto>> GetHistorialAsync(
            int suscripcionId);

        // Cancelar una suscripción pendiente.
        Task<SeguimientoResponseDto> CancelarAsync(
            int suscripcionId);
    }
}
