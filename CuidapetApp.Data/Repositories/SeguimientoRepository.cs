
using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CuidapetApp.Data.Repositories
{
    public class SeguimientoRepository : ISeguimientoRepository
    {
        private readonly CuidapetContext _context;

        public SeguimientoRepository(CuidapetContext context)
        {
            _context = context;
        }

        public async Task<List<Suscripcion>> GetPendientesAsync(int clinicaId)
        {
            return await _context.Suscripciones
                .AsNoTracking()
                .Include(s => s.Mascota)
                    .ThenInclude(m => m!.Tutor)
                .Where(s =>
                    s.RenovacionPendiente &&
                    s.Mascota != null &&
                    s.Mascota.Tutor != null &&
                    s.Mascota.Tutor.ClinicaId == clinicaId)
                .OrderBy(s => s.FechaReposicion)
                .ToListAsync();
        }

        public async Task<Suscripcion?> GetPendienteByIdAsync(
            int clinicaId,
            int suscripcionId)
        {
            return await _context.Suscripciones
                .Include(s => s.Mascota)
                    .ThenInclude(m => m!.Tutor)
                .FirstOrDefaultAsync(s =>
                    s.Id == suscripcionId &&
                    s.RenovacionPendiente &&
                    s.Mascota != null &&
                    s.Mascota.Tutor != null &&
                    s.Mascota.Tutor.ClinicaId == clinicaId);
        }

        public async Task<List<Seguimiento>> GetHistorialAsync(
            int clinicaId,
            int suscripcionId)
        {
            return await _context.Seguimientos
                .AsNoTracking()
                .Include(s => s.Usuario)
                .Include(s => s.Suscripcion)
                    .ThenInclude(s => s!.Mascota)
                        .ThenInclude(m => m!.Tutor)
                .Where(s =>
                    s.SuscripcionId == suscripcionId &&
                    s.Suscripcion != null &&
                    s.Suscripcion.Mascota != null &&
                    s.Suscripcion.Mascota.Tutor != null &&
                    s.Suscripcion.Mascota.Tutor.ClinicaId == clinicaId)
                .OrderByDescending(s => s.Fecha)
                .ToListAsync();
        }

        public async Task AddSeguimientoAsync(Seguimiento seguimiento)
        {
            await _context.Seguimientos.AddAsync(seguimiento);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
