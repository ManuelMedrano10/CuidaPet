using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Services;
using CuidapetApp.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CuidapetApp.Web.Controllers
{
    /// <summary>HU-001: panel de la clínica con los pedidos de renovación y los avisos de seguimiento.</summary>
    [Authorize(Roles = AppRoles.PersonalClinica)]
    public class PedidosController : AppControllerBase
    {
        private readonly IPedidoService _pedidoService;
        private readonly IRecordatorioService _recordatorioService;
        private readonly IFechaActual _fecha;
        private readonly IWebHostEnvironment _environment;

        public PedidosController(IPedidoService pedidoService, IRecordatorioService recordatorioService,
            IFechaActual fecha, IWebHostEnvironment environment)
        {
            _pedidoService = pedidoService;
            _recordatorioService = recordatorioService;
            _fecha = fecha;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.Hoy = _fecha.Hoy;
            ViewBag.PermiteSimularFecha = _environment.IsDevelopment();
            return View(await _pedidoService.GetPanelAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Mensajes() => View(await _pedidoService.GetMensajesWhatsAppAsync());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarDespachado(int id)
        {
            var result = await _pedidoService.MarcarDespachadoAsync(id);
            if (result.HasError) ShowError(result.Error!); else ShowSuccess(result.Message!);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarLeida(int id)
        {
            var result = await _pedidoService.MarcarNotificacionLeidaAsync(id);
            if (result.HasError) ShowError(result.Error!); else ShowSuccess(result.Message!);
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Ejecuta ahora la revisión de recordatorios (normalmente la hace la tarea en segundo plano).
        /// En desarrollo permite indicar otra fecha para demostrar el paso de los días.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Administrador)]
        public async Task<IActionResult> EjecutarRecordatorios(DateOnly? fecha)
        {
            var dia = _environment.IsDevelopment() && fecha is not null ? fecha.Value : _fecha.Hoy;
            var resumen = await _recordatorioService.ProcesarAsync(dia);
            ShowSuccess(resumen.ToString());
            return RedirectToAction(nameof(Index));
        }
    }
}
