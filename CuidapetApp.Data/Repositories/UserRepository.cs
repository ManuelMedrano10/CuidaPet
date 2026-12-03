using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CuidapetApp.Data.Repositories
{
    public class UserRepository : GenericRepository<User, int>, IUserRepository
    {
        public UserRepository(CuidapetContext context) : base(context)
        {
        }

        public async Task<User?> GetByEmailWithClinicaAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;

            var normalized = email.Trim().ToLowerInvariant();

            return await _context.Users
                .Include(u => u.Clinica)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalized);
        }

        public async Task<User?> GetByIdWithClinicaAsync(int id)
        {
            return await _context.Users
                .AsNoTracking()
                .Include(u => u.Clinica)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            var normalized = email.Trim().ToLowerInvariant();

            return await _context.Users.AnyAsync(u => u.Email.ToLower() == normalized);
        }

        public async Task<bool> IsActiveWithClinicaAsync(int id)
        {
            return await _context.Users
                .AnyAsync(u => u.Id == id && u.IsActive && u.Clinica != null && u.Clinica.Activa);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
