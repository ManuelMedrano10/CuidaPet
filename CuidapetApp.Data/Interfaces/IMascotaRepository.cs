using CuidapetApp.Data.Entities;

namespace CuidapetApp.Data.Interfaces
{
    public interface IMascotaRepository : IGenericRepository<Mascota, int>
    {
        Task<Mascota?> GetByIdWithTutorAsync(int id);
        Task SaveChangesAsync();
    }
}
