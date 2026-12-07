using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CuidapetApp.Data.Repositories
{
    public class SuscripcionRepository : GenericRepository<Suscripcion, int>, ISuscripcionRepository
    {
        public SuscripcionRepository(CuidapetContext context) : base(context)
        {
        }

        public async Task<List<Suscripcion>> GetActivasParaRecordatoriosAsync()
        {
            return await _context.Suscripciones
                .Include(s => s.Mascota!)
                    .ThenInclude(m => m.Tutor!)
                        .ThenInclude(t => t.Clinica)
                .Include(s => s.Enlaces)
                .Include(s => s.Recordatorios)
                .Where(s => s.Estado == EstadoSuscripcion.Activa)
                .OrderBy(s => s.Id)
                .ToListAsync();
        }

        public async Task<EnlaceRenovacion?> GetEnlaceByTokenAsync(string token)
        {
            return await _context.EnlacesRenovacion
                .Include(e => e.Suscripcion!)
                    .ThenInclude(s => s.Mascota!)
                        .ThenInclude(m => m.Tutor!)
                            .ThenInclude(t => t.Clinica)
                .FirstOrDefaultAsync(e => e.Token == token);
        }

        public async Task<bool> ExistsTokenAsync(string token)
        {
            return await _context.EnlacesRenovacion.AnyAsync(e => e.Token == token);
        }

        public void AddEnlace(EnlaceRenovacion enlace) => _context.EnlacesRenovacion.Add(enlace);

        public void AddRecordatorio(RecordatorioEnviado recordatorio) => _context.RecordatoriosEnviados.Add(recordatorio);

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
