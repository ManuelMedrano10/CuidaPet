using System.Security.Claims;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Interfaces;
using CuidapetApp.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CuidapetApp.Web.Controllers
{
    [Authorize(Roles = AppRoles.Administrador)]
    public class InventarioController : AppControllerBase
    {
        private readonly IInventarioService _inventarioService;

        public InventarioController(IInventarioService inventarioService)
        {
            _inventarioService = inventarioService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var clinicaId = GetClinicaId();
            if (clinicaId <= 0) return Forbid();

            var productos = await _inventarioService.ListarProductosAsync(clinicaId);
            ViewBag.AlertasStockBajo = await _inventarioService.ObtenerAlertasStockBajoAsync(clinicaId);
            return View(productos);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var clinicaId = GetClinicaId();
            if (clinicaId <= 0) return Forbid();

            var producto = await _inventarioService.ObtenerProductoAsync(id, clinicaId);
            if (producto is null)
            {
                ShowError("El producto solicitado no existe o no pertenece a su clínica.");
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Movimientos = await _inventarioService.ObtenerMovimientosAsync(id, clinicaId);
            return View(producto);
        }

        [HttpGet]
        public IActionResult Create() => View(new ProductoInventarioRequestDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductoInventarioRequestDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var clinicaId = GetClinicaId();
            var userId = GetUserId();
            if (clinicaId <= 0 || userId <= 0) return Forbid();

            var result = await _inventarioService.CrearProductoAsync(clinicaId, userId, model);
            if (!result.Exito)
            {
                ModelState.AddModelError(string.Empty, result.Mensaje ?? "No se pudo registrar el producto.");
                return View(model);
            }

            ShowSuccess(result.Mensaje!);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var clinicaId = GetClinicaId();
            if (clinicaId <= 0) return Forbid();

            var producto = await _inventarioService.ObtenerProductoAsync(id, clinicaId);
            if (producto is null)
            {
                ShowError("El producto solicitado no existe o no pertenece a su clínica.");
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ProductoId = id;
            return View(new ProductoInventarioRequestDto
            {
                Nombre = producto.Nombre,
                Presentacion = producto.Presentacion,
                Precio = producto.Precio,
                CantidadDisponible = producto.CantidadDisponible,
                StockMinimo = producto.StockMinimo
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductoInventarioRequestDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ProductoId = id;
                return View(model);
            }

            var clinicaId = GetClinicaId();
            if (clinicaId <= 0) return Forbid();

            var result = await _inventarioService.ActualizarProductoAsync(id, clinicaId, model);
            if (!result.Exito)
            {
                ModelState.AddModelError(string.Empty, result.Mensaje ?? "No se pudo actualizar el producto.");
                ViewBag.ProductoId = id;
                return View(model);
            }

            ShowSuccess(result.Mensaje!);
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarEntrada(MovimientoInventarioRequestDto model)
        {
            var clinicaId = GetClinicaId();
            var userId = GetUserId();
            if (clinicaId <= 0 || userId <= 0) return Forbid();

            if (!ModelState.IsValid)
            {
                ShowError("Verifique los datos de la entrada de mercancía.");
                return RedirectToAction(nameof(Details), new { id = model.ProductoInventarioId });
            }

            var result = await _inventarioService.RegistrarEntradaAsync(clinicaId, userId, model);
            if (!result.Exito)
                ShowError(result.Mensaje ?? "No se pudo registrar la entrada.");
            else
                ShowSuccess(result.Mensaje!);

            return RedirectToAction(nameof(Details), new { id = model.ProductoInventarioId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarAjuste(MovimientoInventarioRequestDto model)
        {
            var clinicaId = GetClinicaId();
            var userId = GetUserId();
            if (clinicaId <= 0 || userId <= 0) return Forbid();

            if (!ModelState.IsValid)
            {
                ShowError("Verifique los datos del ajuste de inventario.");
                return RedirectToAction(nameof(Details), new { id = model.ProductoInventarioId });
            }

            var result = await _inventarioService.RegistrarAjusteManualAsync(clinicaId, userId, model);
            if (!result.Exito)
                ShowError(result.Mensaje ?? "No se pudo registrar el ajuste.");
            else
                ShowSuccess(result.Mensaje!);

            return RedirectToAction(nameof(Details), new { id = model.ProductoInventarioId });
        }

        [HttpGet]
        public async Task<IActionResult> Alertas()
        {
            var clinicaId = GetClinicaId();
            if (clinicaId <= 0) return Forbid();

            var alertas = await _inventarioService.ObtenerAlertasStockBajoAsync(clinicaId);
            return Json(alertas);
        }

        private int GetClinicaId() =>
            int.TryParse(User.FindFirstValue(CuidapetClaimTypes.ClinicaId), out var id) ? id : 0;

        private int GetUserId() =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
    }
}