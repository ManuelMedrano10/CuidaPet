
using System.Security.Claims;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Interfaces;
using CuidapetApp.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CuidapetApp.Web.Controllers
{
    [Authorize(Roles = AppRoles.PersonalClinica)]
    public class SeguimientoController : AppControllerBase
    {
        private readonly ISeguimientoService _seguimientoService;

        public SeguimientoController(
            ISeguimientoService seguimientoService)
        {
            _seguimientoService = seguimientoService;
        }

        // RF-01, RF-02 y RF-03
        [HttpGet]
        public async Task<IActionResult> Index(
            int? diasMinimos,
            int? diasMaximos)
        {
            var clinicaId = GetClinicaId();

            if (clinicaId <= 0)
                return Forbid();

            var pendientes =
                await _seguimientoService.GetPendientesAsync(
                    diasMinimos,
                    diasMaximos);

            ViewBag.DiasMinimos = diasMinimos;
            ViewBag.DiasMaximos = diasMaximos;

            return View(pendientes);
        }

        // RF-04
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(
            SeguimientoRequestDto model)
        {
            if (!ModelState.IsValid)
            {
                ShowError("Verifique los datos del seguimiento.");
                return RedirectToAction(nameof(Index));
            }

            var clinicaId = GetClinicaId();
            var userId = GetUserId();

            if (clinicaId <= 0 || userId <= 0)
                return Forbid();

            var resultado =
                await _seguimientoService.RegistrarAsync(model);

            if (resultado.HasError)
                ShowError(resultado.Message);
            else
                ShowSuccess(resultado.Message);

            return RedirectToAction(nameof(Index));
        }

        // RF-05
        [HttpGet]
        public async Task<IActionResult> Historial(int suscripcionId)
        {
            if (suscripcionId <= 0)
                return BadRequest();

            if (GetClinicaId() <= 0)
                return Forbid();

            var historial =
                await _seguimientoService.GetHistorialAsync(
                    suscripcionId);

            return Json(historial);
        }

        // RF-06
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int suscripcionId)
        {
            var clinicaId = GetClinicaId();
            var userId = GetUserId();

            if (clinicaId <= 0 || userId <= 0)
                return Forbid();

            var resultado =
                await _seguimientoService.CancelarAsync(
                    suscripcionId);

            if (resultado.HasError)
                ShowError(resultado.Message);
            else
                ShowSuccess(resultado.Message);

            return RedirectToAction(nameof(Index));
        }

        private int GetClinicaId() =>
            int.TryParse(
                User.FindFirstValue(CuidapetClaimTypes.ClinicaId),
                out var id) ? id : 0;

        private int GetUserId() =>
            int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var id) ? id : 0;
    }
}
