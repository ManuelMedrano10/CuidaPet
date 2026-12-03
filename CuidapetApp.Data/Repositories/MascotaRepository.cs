using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CuidapetApp.Data.Repositories
{
    public class MascotaRepository : GenericRepository<Mascota, int>, IMascotaRepository
    {
        public MascotaRepository(CuidapetContext context) : base(context)
        {
        }

        public async Task<Mascota?> GetByIdWithTutorAsync(int id)
        {
            return await _context.Mascotas
                .Include(m => m.Tutor)
                .Include(m => m.Suscripciones)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
