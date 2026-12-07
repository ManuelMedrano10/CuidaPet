using CuidapetApp.Data.Entities;

namespace CuidapetApp.Data.Interfaces
{
    public interface ISuscripcionRepository : IGenericRepository<Suscripcion, int>
    {
        /// <summary>Suscripciones activas con mascota, tutor, clínica, enlaces y recordatorios ya enviados.</summary>
        Task<List<Suscripcion>> GetActivasParaRecordatoriosAsync();

        /// <summary>Enlace con su suscripción, mascota, tutor y clínica.</summary>
        Task<EnlaceRenovacion?> GetEnlaceByTokenAsync(string token);
        Task<bool> ExistsTokenAsync(string token);
        void AddEnlace(EnlaceRenovacion enlace);
        void AddRecordatorio(RecordatorioEnviado recordatorio);
        Task SaveChangesAsync();
    }
}
