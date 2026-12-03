using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;

namespace CuidapetApp.Data.Interfaces
{
    public interface ITutorRepository : IGenericRepository<Tutor, int>
    {
        Task<List<Tutor>> SearchAsync(int clinicaId, TutorFilterDto filter);
        Task<Tutor?> GetByIdAsync(int clinicaId, int id);
        Task<Tutor?> GetPerfilAsync(int clinicaId, int id);
        Task<bool> ExistsAsync(int clinicaId, int id);
        Task<bool> ExistsByTelefonoAsync(int clinicaId, string telefonoNormalizado, int excludeId = 0);
        Task SaveChangesAsync();
    }
}
