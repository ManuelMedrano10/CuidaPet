using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Interfaces;
using Microsoft.Extensions.Logging;

namespace CuidapetApp.Data.Services
{
    public class InventarioService : IInventarioService
    {
        private readonly IInventarioRepository _repository;
        private readonly ILogger<InventarioService> _logger;

        public InventarioService(IInventarioRepository repository, ILogger<InventarioService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<List<ProductoInventarioListItemDto>> ListarProductosAsync(int clinicaId)
        {
            if (clinicaId <= 0) return [];

            var productos = await _repository.GetByClinicaAsync(clinicaId);
            return productos.Select(MapToDto).ToList();
        }

        public async Task<ProductoInventarioListItemDto?> ObtenerProductoAsync(int id, int clinicaId)
        {
            if (id <= 0 || clinicaId <= 0) return null;

            var producto = await _repository.GetByIdAsync(id, clinicaId);
            return producto is null ? null : MapToDto(producto);
        }

        public async Task<List<AlertaStockBajoDto>> ObtenerAlertasStockBajoAsync(int clinicaId)
        {
            if (clinicaId <= 0) return [];

            var productos = await _repository.GetConStockBajoAsync(clinicaId);
            return productos.Select(p => new AlertaStockBajoDto
            {
                ProductoId = p.Id,
                Nombre = p.Nombre,
                Presentacion = p.Presentacion,
                CantidadDisponible = p.CantidadDisponible,
                StockMinimo = p.StockMinimo
            }).ToList();
        }

        public async Task<List<MovimientoInventarioItemDto>> ObtenerMovimientosAsync(int productoId, int clinicaId)
        {
            if (productoId <= 0 || clinicaId <= 0) return [];

            var movimientos = await _repository.GetMovimientosAsync(productoId, clinicaId);
            return movimientos.Select(m => new MovimientoInventarioItemDto
            {
                Id = m.Id,
                Tipo = m.Tipo,
                CantidadDelta = m.CantidadDelta,
                StockResultante = m.StockResultante,
                Motivo = m.Motivo,
                UserId = m.UserId,
                UsuarioNombre = m.User is null ? null : $"{m.User.Name} {m.User.LastName}".Trim(),
                PedidoReferencia = m.PedidoReferencia,
                Fecha = m.Fecha
            }).ToList();
        }

        public async Task<InventarioResultDto<ProductoInventarioListItemDto>> CrearProductoAsync(int clinicaId, int userId, ProductoInventarioRequestDto? dto)
        {
            if (dto is null)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Los datos del producto son obligatorios.");

            if (clinicaId <= 0 || userId <= 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Contexto de clínica o usuario inválido.");

            var nombre = dto.Nombre?.Trim() ?? string.Empty;
            var presentacion = dto.Presentacion?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(presentacion))
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("El nombre y la presentación son obligatorios.");

            if (dto.Precio < 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("El precio no puede ser negativo.");

            if (dto.CantidadDisponible < 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Las existencias iniciales no pueden ser negativas.");

            if (dto.StockMinimo < 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("El stock mínimo no puede ser negativo.");

            if (await _repository.ExistsDuplicateAsync(clinicaId, nombre, presentacion))
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Ya existe un producto con el mismo nombre y presentación en esta clínica.");

            var ahora = DateTime.UtcNow;
            var producto = new ProductoInventario
            {
                ClinicaId = clinicaId,
                Nombre = nombre,
                Presentacion = presentacion,
                Precio = dto.Precio,
                CantidadDisponible = dto.CantidadDisponible,
                StockMinimo = dto.StockMinimo,
                CreatedAt = ahora
            };

            if (dto.CantidadDisponible > 0)
            {
                producto.Movimientos.Add(new MovimientoInventario
                {
                    ClinicaId = clinicaId,
                    Tipo = TipoMovimientoInventario.Entrada,
                    CantidadDelta = dto.CantidadDisponible,
                    StockResultante = dto.CantidadDisponible,
                    Motivo = "Stock inicial",
                    UserId = userId,
                    Fecha = ahora
                });
            }

            await _repository.AddProductoAsync(producto);
            await _repository.SaveChangesAsync();

            _logger.LogInformation("Producto de inventario {ProductoId} creado en clínica {ClinicaId} por usuario {UserId}.", producto.Id, clinicaId, userId);

            return InventarioResultDto<ProductoInventarioListItemDto>.Ok(MapToDto(producto), "Producto registrado correctamente.");
        }

        public async Task<InventarioResultDto<ProductoInventarioListItemDto>> ActualizarProductoAsync(int id, int clinicaId, ProductoInventarioRequestDto? dto)
        {
            if (dto is null)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Los datos del producto son obligatorios.");

            if (id <= 0 || clinicaId <= 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Identificador de producto o clínica inválido.");

            var producto = await _repository.GetByIdAsync(id, clinicaId);
            if (producto is null)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Producto no encontrado.");

            var nombre = dto.Nombre?.Trim() ?? string.Empty;
            var presentacion = dto.Presentacion?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(presentacion))
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("El nombre y la presentación son obligatorios.");

            if (dto.Precio < 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("El precio no puede ser negativo.");

            if (dto.StockMinimo < 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("El stock mínimo no puede ser negativo.");

            if (await _repository.ExistsDuplicateAsync(clinicaId, nombre, presentacion, id))
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Ya existe otro producto con el mismo nombre y presentación en esta clínica.");

            producto.Nombre = nombre;
            producto.Presentacion = presentacion;
            producto.Precio = dto.Precio;
            producto.StockMinimo = dto.StockMinimo;
            producto.UpdatedAt = DateTime.UtcNow;

            await _repository.SaveChangesAsync();

            return InventarioResultDto<ProductoInventarioListItemDto>.Ok(MapToDto(producto), "Producto actualizado correctamente.");
        }

        public async Task<InventarioResultDto<ProductoInventarioListItemDto>> RegistrarEntradaAsync(int clinicaId, int userId, MovimientoInventarioRequestDto? dto)
        {
            if (dto is null)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Los datos de la entrada son obligatorios.");

            if (clinicaId <= 0 || userId <= 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Contexto de clínica o usuario inválido.");

            if (dto.Cantidad <= 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("La cantidad de entrada debe ser mayor que cero.");

            var producto = await _repository.GetByIdAsync(dto.ProductoInventarioId, clinicaId);
            if (producto is null)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Producto no encontrado.");

            var ahora = DateTime.UtcNow;
            producto.CantidadDisponible += dto.Cantidad;
            producto.UpdatedAt = ahora;

            var movimiento = new MovimientoInventario
            {
                ProductoInventarioId = producto.Id,
                ClinicaId = clinicaId,
                Tipo = TipoMovimientoInventario.Entrada,
                CantidadDelta = dto.Cantidad,
                StockResultante = producto.CantidadDisponible,
                Motivo = string.IsNullOrWhiteSpace(dto.Motivo) ? "Entrada de mercancía" : dto.Motivo.Trim(),
                UserId = userId,
                Fecha = ahora
            };

            await _repository.AddMovimientoAsync(movimiento);
            await _repository.SaveChangesAsync();

            _logger.LogInformation("Entrada de {Cantidad} unidades registrada en producto {ProductoId} por usuario {UserId}.", dto.Cantidad, producto.Id, userId);

            return InventarioResultDto<ProductoInventarioListItemDto>.Ok(MapToDto(producto), "Entrada de mercancía registrada correctamente.");
        }

        public async Task<InventarioResultDto<ProductoInventarioListItemDto>> RegistrarAjusteManualAsync(int clinicaId, int userId, MovimientoInventarioRequestDto? dto)
        {
            if (dto is null)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Los datos del ajuste son obligatorios.");

            if (clinicaId <= 0 || userId <= 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Contexto de clínica o usuario inválido.");

            if (dto.Cantidad == 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("La cantidad del ajuste no puede ser cero.");

            var producto = await _repository.GetByIdAsync(dto.ProductoInventarioId, clinicaId);
            if (producto is null)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Producto no encontrado.");

            var nuevoStock = producto.CantidadDisponible + dto.Cantidad;
            if (nuevoStock < 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail(
                    $"Ajuste rechazado: las existencias no pueden quedar en negativo (disponible actual: {producto.CantidadDisponible}).");

            var ahora = DateTime.UtcNow;
            producto.CantidadDisponible = nuevoStock;
            producto.UpdatedAt = ahora;

            var movimiento = new MovimientoInventario
            {
                ProductoInventarioId = producto.Id,
                ClinicaId = clinicaId,
                Tipo = TipoMovimientoInventario.AjusteManual,
                CantidadDelta = dto.Cantidad,
                StockResultante = nuevoStock,
                Motivo = string.IsNullOrWhiteSpace(dto.Motivo) ? "Ajuste manual de inventario" : dto.Motivo.Trim(),
                UserId = userId,
                Fecha = ahora
            };

            await _repository.AddMovimientoAsync(movimiento);
            await _repository.SaveChangesAsync();

            _logger.LogInformation("Ajuste manual de {Cantidad} en producto {ProductoId} por usuario {UserId}. Stock resultante: {Stock}.", dto.Cantidad, producto.Id, userId, nuevoStock);

            return InventarioResultDto<ProductoInventarioListItemDto>.Ok(MapToDto(producto), "Ajuste registrado correctamente.");
        }

        public async Task<InventarioResultDto<ProductoInventarioListItemDto>> DescontarPorPedidoPagadoAsync(
            int clinicaId,
            int productoId,
            int cantidad,
            string pedidoReferencia,
            bool pagoAprobado)
        {
            if (!pagoAprobado)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("El inventario solo puede descontarse cuando el pago es aprobado por la pasarela.");

            if (clinicaId <= 0 || productoId <= 0 || cantidad <= 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Parámetros de descuento inválidos.");

            var producto = await _repository.GetByIdAsync(productoId, clinicaId);
            if (producto is null)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail("Producto no encontrado.");

            var nuevoStock = producto.CantidadDisponible - cantidad;
            if (nuevoStock < 0)
                return InventarioResultDto<ProductoInventarioListItemDto>.Fail(
                    $"Stock insuficiente para despachar el pedido (disponible: {producto.CantidadDisponible}, requerido: {cantidad}).");

            var ahora = DateTime.UtcNow;
            producto.CantidadDisponible = nuevoStock;
            producto.UpdatedAt = ahora;

            var movimiento = new MovimientoInventario
            {
                ProductoInventarioId = producto.Id,
                ClinicaId = clinicaId,
                Tipo = TipoMovimientoInventario.DescuentoPedido,
                CantidadDelta = -cantidad,
                StockResultante = nuevoStock,
                Motivo = $"Descuento por pedido pagado {pedidoReferencia?.Trim()}",
                PedidoReferencia = pedidoReferencia?.Trim(),
                Fecha = ahora
            };

            await _repository.AddMovimientoAsync(movimiento);
            await _repository.SaveChangesAsync();

            _logger.LogInformation("Descuento de {Cantidad} unidades en producto {ProductoId} por pedido {Pedido}. Stock resultante: {Stock}.", cantidad, producto.Id, pedidoReferencia, nuevoStock);

            return InventarioResultDto<ProductoInventarioListItemDto>.Ok(MapToDto(producto), "Inventario descontado correctamente.");
        }

        private static ProductoInventarioListItemDto MapToDto(ProductoInventario p) => new()
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Presentacion = p.Presentacion,
            Precio = p.Precio,
            CantidadDisponible = p.CantidadDisponible,
            StockMinimo = p.StockMinimo,
            TieneStockBajo = p.TieneStockBajo,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };
    }
}