using CuidapetApp.Data.Services;
using CuidapetApp.Data.Services.Integraciones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CuidapetApp.Web.Controllers
{
    /// <summary>
    /// Simula la página de pago alojada de Azul / CardNET (en producción vive en el dominio de la pasarela).
    /// Los datos de tarjeta solo existen durante esta petición: no se guardan, no se registran en el log
    /// y no se vuelven a mostrar en la página.
    /// </summary>
    [AllowAnonymous]
    [Route("pasarela-azul/{sesion}")]
    public class PasarelaSimuladaController : Controller
    {
        private readonly AzulCardNetSimulada _pasarela;
        private readonly IFechaActual _fecha;

        public PasarelaSimuladaController(AzulCardNetSimulada pasarela, IFechaActual fecha)
        {
            _pasarela = pasarela;
            _fecha = fecha;
        }

        [HttpGet("")]
        public IActionResult Pagar(string sesion)
        {
            var sesionPago = _pasarela.ObtenerSesion(sesion);
            if (sesionPago is null) return NotFound();

            if (sesionPago.Resultado is { Aprobado: true }) return Redirect(sesionPago.UrlRetornoConSesion);

            return View(sesionPago);
        }

        [HttpPost("")]
        [ValidateAntiForgeryToken]
        public IActionResult Pagar(string sesion, string? numeroTarjeta, string? vencimiento, string? cvv)
        {
            var sesionPago = _pasarela.ObtenerSesion(sesion);
            if (sesionPago is null) return NotFound();

            var resultado = _pasarela.Procesar(sesion, numeroTarjeta, vencimiento, cvv, _fecha.Hoy, out var errorFormato);
            if (resultado is null)
            {
                ViewBag.Error = errorFormato;
                return View(sesionPago);
            }

            return Redirect(sesionPago.UrlRetornoConSesion);
        }

        [HttpPost("cancelar")]
        [ValidateAntiForgeryToken]
        public IActionResult Cancelar(string sesion)
        {
            var sesionPago = _pasarela.ObtenerSesion(sesion);
            if (sesionPago is null) return NotFound();

            return Redirect(sesionPago.UrlCancelar);
        }
    }
}
