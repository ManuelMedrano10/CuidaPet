using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Interfaces;
using CuidapetApp.Data.Services;
using Microsoft.EntityFrameworkCore;

namespace CuidapetApp.Data.Repositories
{
    public class TutorRepository : GenericRepository<Tutor, int>, ITutorRepository
    {
        public TutorRepository(CuidapetContext context) : base(context)
        {
        }

        public async Task<List<Tutor>> SearchAsync(int clinicaId, TutorFilterDto filter)
        {
            var tutores = await _context.Tutores
                .AsNoTracking()
                .Include(t => t.Mascotas)
                    .ThenInclude(m => m.Suscripciones)
                .Where(t => t.ClinicaId == clinicaId)
                .ToListAsync();

            // El filtro se aplica en memoria para comparar sin tildes ni mayúsculas ("Peña" = "pena")
            // y para comparar teléfonos solo por sus dígitos, escritos como se escriban.
            var texto = filter.Texto?.Trim();
            if (!string.IsNullOrEmpty(texto))
            {
                if (TextoBusqueda.PareceTelefono(texto))
                {
                    var digitos = TelefonoWhatsApp.SoloDigitos(texto);
                    tutores = tutores
                        .Where(t => TelefonoWhatsApp.SoloDigitos(t.TelefonoWhatsApp).Contains(digitos))
                        .ToList();
                }
                else
                {
                    var buscado = TextoBusqueda.Normalizar(texto);
                    tutores = tutores
                        .Where(t => TextoBusqueda.Normalizar(t.Nombre).Contains(buscado))
                        .ToList();
                }
            }

            return tutores
                .OrderBy(t => t.Nombre, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        public async Task<Tutor?> GetByIdAsync(int clinicaId, int id)
        {
            return await _context.Tutores
                .FirstOrDefaultAsync(t => t.Id == id && t.ClinicaId == clinicaId);
        }

        public async Task<Tutor?> GetPerfilAsync(int clinicaId, int id)
        {
            return await _context.Tutores
                .AsNoTracking()
                .Include(t => t.Mascotas)
                    .ThenInclude(m => m.Suscripciones)
                .FirstOrDefaultAsync(t => t.Id == id && t.ClinicaId == clinicaId);
        }

        public async Task<bool> ExistsAsync(int clinicaId, int id)
        {
            return await _context.Tutores.AnyAsync(t => t.Id == id && t.ClinicaId == clinicaId);
        }

        public async Task<bool> ExistsByTelefonoAsync(int clinicaId, string telefonoNormalizado, int excludeId = 0)
        {
            return await _context.Tutores.AnyAsync(t =>
                t.ClinicaId == clinicaId &&
                t.TelefonoWhatsApp == telefonoNormalizado &&
                t.Id != excludeId);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
