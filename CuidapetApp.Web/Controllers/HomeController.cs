using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Interfaces;
using CuidapetApp.Data.Services;
using CuidapetApp.Web.Common;
using CuidapetApp.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CuidapetApp.Web.Controllers
{
    [Authorize(Roles = AppRoles.PersonalClinica)]
    public class HomeController : AppControllerBase
    {
        private readonly IPedidoService _pedidoService;
        private readonly IInventarioService _inventarioService;
        private readonly ISeguimientoService _seguimientoService;
        private readonly IFechaActual _fecha;
        private readonly ICurrentUser _currentUser;

        public HomeController(
            IPedidoService pedidoService,
            IInventarioService inventarioService,
            ISeguimientoService seguimientoService,
            IFechaActual fecha,
            ICurrentUser currentUser)
        {
            _pedidoService = pedidoService;
            _inventarioService = inventarioService;
            _seguimientoService = seguimientoService;
            _fecha = fecha;
            _currentUser = currentUser;
        }

        public async Task<IActionResult> Index()
        {
            var clinicaId = _currentUser.ClinicaId ?? 0;
            var hoy = _fecha.Hoy;

            var panelPedidos = await _pedidoService.GetPanelAsync();
            var alertasStock = clinicaId > 0
                ? await _inventarioService.ObtenerAlertasStockBajoAsync(clinicaId)
                : [];
            var atrasos = await _seguimientoService.GetPendientesAsync(null, null);

            var listos = panelPedidos.Pedidos
                .Where(p => p.Estado == EstadoPedido.Pagado)
                .ToList();

            var vm = new ResumenClinicaViewModel
            {
                Hoy = hoy,
                RenovacionesHoy = panelPedidos.Pedidos.Count(p =>
                    p.Estado != EstadoPedido.PendientePago && p.FechaEntrega == hoy),
                PedidosListosDespacho = listos,
                AlertasStockBajo = alertasStock,
                ClientesAtraso = atrasos
            };

            return View(vm);
        }
    }
}
