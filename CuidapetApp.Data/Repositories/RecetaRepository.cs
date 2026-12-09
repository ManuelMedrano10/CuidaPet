using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CuidapetApp.Data.Repositories
{
    public class RecetaRepository : GenericRepository<Receta, int>, IRecetaRepository
    {
        public RecetaRepository(CuidapetContext context) : base(context)
        {
        }

        public async Task<Mascota?> GetMascotaAsync(int clinicaId, int mascotaId)
        {
            return await _context.Mascotas
                .Include(m => m.Tutor)
                .FirstOrDefaultAsync(m => m.Id == mascotaId && m.Tutor != null && m.Tutor.ClinicaId == clinicaId);
        }

        public async Task<List<Mascota>> ListMascotasAsync(int clinicaId)
        {
            return await _context.Mascotas
                .AsNoTracking()
                .Include(m => m.Tutor)
                .Include(m => m.Suscripciones)
                .Where(m => m.Tutor != null && m.Tutor.ClinicaId == clinicaId)
                .ToListAsync();
        }

        public async Task<Mascota?> GetMascotaConRecetasAsync(int clinicaId, int mascotaId)
        {
            return await _context.Mascotas
                .AsNoTracking()
                .Include(m => m.Tutor)
                .Include(m => m.Suscripciones)
                    .ThenInclude(s => s.Receta!)
                        .ThenInclude(r => r.Veterinario)
                .Include(m => m.Suscripciones)
                    .ThenInclude(s => s.Cambios)
                        .ThenInclude(c => c.Usuario)
                .FirstOrDefaultAsync(m => m.Id == mascotaId && m.Tutor != null && m.Tutor.ClinicaId == clinicaId);
        }

        public async Task<Suscripcion?> GetSuscripcionAsync(int clinicaId, int suscripcionId)
        {
            return await _context.Suscripciones
                .Include(s => s.Receta)
                .Include(s => s.Mascota!)
                    .ThenInclude(m => m.Tutor)
                .FirstOrDefaultAsync(s => s.Id == suscripcionId
                                          && s.Mascota != null
                                          && s.Mascota.Tutor != null
                                          && s.Mascota.Tutor.ClinicaId == clinicaId);
        }

        public async Task<List<Suscripcion>> ListSuscripcionesVigentesAsync(int mascotaId)
        {
            return await _context.Suscripciones
                .AsNoTracking()
                .Where(s => s.MascotaId == mascotaId && s.Estado != EstadoSuscripcion.Cancelada)
                .ToListAsync();
        }

        public void AddReceta(Receta receta) => _context.Recetas.Add(receta);

        public void AddSuscripcion(Suscripcion suscripcion) => _context.Suscripciones.Add(suscripcion);

        public void AddCambio(CambioSuscripcion cambio) => _context.CambiosSuscripcion.Add(cambio);

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
