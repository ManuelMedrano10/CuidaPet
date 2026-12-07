using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Services;
using CuidapetApp.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CuidapetApp.Web.Controllers
{
    /// <summary>
    /// HU-001: página pública que abre el tutor desde el enlace de WhatsApp para renovar, pagar y programar la entrega.
    /// No requiere iniciar sesión: el enlace único es el que identifica la suscripción.
    /// </summary>
    [AllowAnonymous]
    public class RenovacionController : AppControllerBase
    {
        private readonly IRenovacionService _renovacionService;

        public RenovacionController(IRenovacionService renovacionService)
        {
            _renovacionService = renovacionService;
        }

        [HttpGet("/" + EnlaceRenovacionUrl.Ruta + "/{token}")]
        public async Task<IActionResult> Index(string token)
        {
            var resumen = await _renovacionService.GetResumenAsync(token);
            if (!resumen.Disponible) return View("NoDisponible", resumen);

            ViewBag.Resumen = resumen;
            return View(new RenovacionEntregaRequestDto { Token = resumen.Token, FechaEntrega = resumen.FechaEntregaMinima });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pagar(RenovacionEntregaRequestDto model)
        {
            if (!ModelState.IsValid) return await FormViewAsync(model);

            var urlRetorno = Url.Action(nameof(Retorno), "Renovacion", null, Request.Scheme)!;
            var urlCancelar = Url.Action(nameof(Index), "Renovacion", new { token = model.Token }, Request.Scheme)!;

            var result = await _renovacionService.IniciarPagoAsync(model, urlRetorno, urlCancelar);

            if (result.EnlaceNoDisponible) return NoDisponible(result);

            if (result.HasError)
            {
                AddServiceErrors(result.Errores, result.Error);
                return await FormViewAsync(model);
            }

            // Los datos de tarjeta se escriben en la página de la pasarela, nunca en Cuidapet.
            return LocalRedirect(result.UrlPago!);
        }

        /// <summary>La pasarela devuelve aquí al cliente; el resultado se consulta a la pasarela con el id de la sesión.</summary>
        [HttpGet]
        public async Task<IActionResult> Retorno(string sesion)
        {
            var result = await _renovacionService.ConfirmarPagoAsync(sesion);

            if (!result.HasError) return View("Confirmado", result);

            if (result.PagoRechazado && !string.IsNullOrEmpty(result.Token))
            {
                ShowError(result.Error!);
                return RedirectToAction(nameof(Index), new { token = result.Token });
            }

            return NoDisponible(result);
        }

        #region Auxiliares privados
        private async Task<IActionResult> FormViewAsync(RenovacionEntregaRequestDto model)
        {
            var resumen = await _renovacionService.GetResumenAsync(model.Token);
            if (!resumen.Disponible) return View("NoDisponible", resumen);

            ViewBag.Resumen = resumen;
            return View(nameof(Index), model);
        }

        private ViewResult NoDisponible(RenovacionResponseDto result) => View("NoDisponible", new RenovacionResumenDto
        {
            Disponible = false,
            MotivoNoDisponible = result.Error,
            ClinicaNombre = result.ClinicaNombre ?? string.Empty,
            ClinicaTelefono = result.ClinicaTelefono,
            ClinicaDireccion = result.ClinicaDireccion
        });
        #endregion
    }
}
