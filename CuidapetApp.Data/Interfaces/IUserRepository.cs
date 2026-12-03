using CuidapetApp.Data.Entities;

namespace CuidapetApp.Data.Interfaces
{
    public interface IUserRepository : IGenericRepository<User, int>
    {
        Task<User?> GetByEmailWithClinicaAsync(string email);
        Task<User?> GetByIdWithClinicaAsync(int id);
        Task<bool> ExistsByEmailAsync(string email);
        Task<bool> IsActiveWithClinicaAsync(int id);
        Task SaveChangesAsync();
    }
}
