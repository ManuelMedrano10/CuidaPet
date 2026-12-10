
using CuidapetApp.Data.Entities;

namespace CuidapetApp.Data.Interfaces
{
    public interface ISeguimientoRepository
    {
        // Obtener suscripciones pendientes de una clínica.
        Task<List<Suscripcion>> GetPendientesAsync(int clinicaId);

        // Obtener una suscripción pendiente específica.
        Task<Suscripcion?> GetPendienteByIdAsync(
            int clinicaId,
            int suscripcionId);

        // Consultar el historial de una suscripción.
        Task<List<Seguimiento>> GetHistorialAsync(
            int clinicaId,
            int suscripcionId);

        // Registrar un nuevo seguimiento.
        Task AddSeguimientoAsync(Seguimiento seguimiento);

        // Guardar los cambios.
        Task SaveChangesAsync();
    }
}
