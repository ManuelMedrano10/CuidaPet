using CuidapetApp.Data.Entities.Dtos;

namespace CuidapetApp.Data.Services
{
    public interface IRecordatorioService
    {
        /// <summary>
        /// Revisa las suscripciones activas para la fecha indicada: envía el primer recordatorio (RF-01),
        /// el segundo recordatorio (RF-07) y avisa a la clínica de las renovaciones pendientes (RF-08).
        /// Se puede ejecutar varias veces el mismo día: nunca duplica envíos.
        /// </summary>
        Task<ResumenRecordatoriosDto> ProcesarAsync(DateOnly hoy, CancellationToken cancellationToken = default);
    }
}
