using CuidapetApp.Data.Entities;

namespace CuidapetApp.Data.Interfaces
{
    public interface IRecetaRepository : IGenericRepository<Receta, int>
    {
        Task<Mascota?> GetMascotaAsync(int clinicaId, int mascotaId);
        Task<List<Mascota>> ListMascotasAsync(int clinicaId);

        /// <summary>Mascota con tutor y todas sus suscripciones, recetas, veterinarios y cambios.</summary>
        Task<Mascota?> GetMascotaConRecetasAsync(int clinicaId, int mascotaId);

        Task<Suscripcion?> GetSuscripcionAsync(int clinicaId, int suscripcionId);

        /// <summary>Suscripciones activas o pausadas de la mascota (para evitar dos suscripciones del mismo tratamiento).</summary>
        Task<List<Suscripcion>> ListSuscripcionesVigentesAsync(int mascotaId);

        void AddReceta(Receta receta);
        void AddSuscripcion(Suscripcion suscripcion);
        void AddCambio(CambioSuscripcion cambio);
        Task SaveChangesAsync();
    }
}
