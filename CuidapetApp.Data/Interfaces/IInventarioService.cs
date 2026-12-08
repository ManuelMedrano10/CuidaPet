using CuidapetApp.Data.Entities.Dtos;

namespace CuidapetApp.Data.Interfaces
{
    public interface IInventarioService
    {
        Task<List<ProductoInventarioListItemDto>> ListarProductosAsync(int clinicaId);
        Task<ProductoInventarioListItemDto?> ObtenerProductoAsync(int id, int clinicaId);
        Task<List<AlertaStockBajoDto>> ObtenerAlertasStockBajoAsync(int clinicaId);
        Task<List<MovimientoInventarioItemDto>> ObtenerMovimientosAsync(int productoId, int clinicaId);
        Task<InventarioResultDto<ProductoInventarioListItemDto>> CrearProductoAsync(int clinicaId, int userId, ProductoInventarioRequestDto? dto);
        Task<InventarioResultDto<ProductoInventarioListItemDto>> ActualizarProductoAsync(int id, int clinicaId, ProductoInventarioRequestDto? dto);
        Task<InventarioResultDto<ProductoInventarioListItemDto>> RegistrarEntradaAsync(int clinicaId, int userId, MovimientoInventarioRequestDto? dto);
        Task<InventarioResultDto<ProductoInventarioListItemDto>> RegistrarAjusteManualAsync(int clinicaId, int userId, MovimientoInventarioRequestDto? dto);
        Task<InventarioResultDto<ProductoInventarioListItemDto>> DescontarPorPedidoPagadoAsync(int clinicaId, int productoId, int cantidad, string pedidoReferencia, bool pagoAprobado);
    }
}