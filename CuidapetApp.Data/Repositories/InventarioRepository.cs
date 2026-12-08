using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CuidapetApp.Data.Repositories
{
    public class InventarioRepository : IInventarioRepository
    {
        private readonly CuidapetContext _context;

        public InventarioRepository(CuidapetContext context)
        {
            _context = context;
        }

        public async Task<List<ProductoInventario>> GetByClinicaAsync(int clinicaId)
        {
            return await _context.ProductosInventario
                .AsNoTracking()
                .Where(p => p.ClinicaId == clinicaId)
                .OrderBy(p => p.Nombre)
                .ThenBy(p => p.Presentacion)
                .ToListAsync();
        }

        public async Task<ProductoInventario?> GetByIdAsync(int id, int clinicaId)
        {
            return await _context.ProductosInventario
                .FirstOrDefaultAsync(p => p.Id == id && p.ClinicaId == clinicaId);
        }

        public async Task<bool> ExistsDuplicateAsync(int clinicaId, string nombre, string presentacion, int? excludeId = null)
        {
            var nombreNorm = nombre.Trim().ToLowerInvariant();
            var presentacionNorm = presentacion.Trim().ToLowerInvariant();

            return await _context.ProductosInventario
                .AnyAsync(p =>
                    p.ClinicaId == clinicaId &&
                    p.Nombre.ToLower() == nombreNorm &&
                    p.Presentacion.ToLower() == presentacionNorm &&
                    (!excludeId.HasValue || p.Id != excludeId.Value));
        }

        public async Task<List<ProductoInventario>> GetConStockBajoAsync(int clinicaId)
        {
            return await _context.ProductosInventario
                .AsNoTracking()
                .Where(p => p.ClinicaId == clinicaId && p.CantidadDisponible <= p.StockMinimo)
                .OrderBy(p => p.CantidadDisponible)
                .ThenBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<List<MovimientoInventario>> GetMovimientosAsync(int productoId, int clinicaId)
        {
            return await _context.MovimientosInventario
                .AsNoTracking()
                .Include(m => m.User)
                .Where(m => m.ProductoInventarioId == productoId && m.ClinicaId == clinicaId)
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();
        }

        public async Task AddProductoAsync(ProductoInventario producto)
        {
            await _context.ProductosInventario.AddAsync(producto);
        }

        public async Task AddMovimientoAsync(MovimientoInventario movimiento)
        {
            await _context.MovimientosInventario.AddAsync(movimiento);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}