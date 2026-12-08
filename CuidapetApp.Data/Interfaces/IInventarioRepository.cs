using CuidapetApp.Data.Entities;

namespace CuidapetApp.Data.Interfaces
{
    public interface IInventarioRepository
    {
        Task<List<ProductoInventario>> GetByClinicaAsync(int clinicaId);
        Task<ProductoInventario?> GetByIdAsync(int id, int clinicaId);
        Task<bool> ExistsDuplicateAsync(int clinicaId, string nombre, string presentacion, int? excludeId = null);
        Task<List<ProductoInventario>> GetConStockBajoAsync(int clinicaId);
        Task<List<MovimientoInventario>> GetMovimientosAsync(int productoId, int clinicaId);
        Task AddProductoAsync(ProductoInventario producto);
        Task AddMovimientoAsync(MovimientoInventario movimiento);
        Task SaveChangesAsync();
    }
}