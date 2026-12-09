using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Services;
using CuidapetApp.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CuidapetApp.Web.Controllers
{
    /// <summary>
    /// HU-003: recetas de tratamientos continuos. Solo el personal de la clínica ve las recetas;
    /// solo el veterinario las registra, pausa o reanuda; el veterinario o el administrador pueden cancelarlas.
    /// </summary>
    [Authorize(Roles = AppRoles.PersonalClinica)]
    public class RecetasController : AppControllerBase
    {
        private const string RolesCancelar = AppRoles.Veterinario + "," + AppRoles.Administrador;

        private readonly IRecetaService _recetaService;
        private readonly IFechaActual _fecha;

        public RecetasController(IRecetaService recetaService, IFechaActual fecha)
        {
            _recetaService = recetaService;
            _fecha = fecha;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? texto)
        {
            ViewBag.Texto = texto;
            return View(await _recetaService.GetMascotasAsync(texto));
        }

        /// <summary>RF-05: recetas y suscripciones de la mascota.</summary>
        [HttpGet]
        public async Task<IActionResult> Mascota(int id)
        {
            var recetas = await _recetaService.GetRecetasDeMascotaAsync(id);
            if (recetas is null)
            {
                ShowError(RecetaService.MascotaNoRegistrada);
                return RedirectToAction(nameof(Index));
            }

            return View(recetas);
        }

        [HttpGet]
        [Authorize(Roles = AppRoles.Veterinario)]
        public async Task<IActionResult> Create(int mascotaId)
        {
            if (!await LoadFormDataAsync(mascotaId)) return MascotaNoRegistrada();

            return View(new RecetaRequestDto { MascotaId = mascotaId, FechaInicio = _fecha.Hoy, FrecuenciaHoras = 24 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Veterinario)]
        public async Task<IActionResult> Create(RecetaRequestDto model)
        {
            if (!ModelState.IsValid) return await FormViewAsync(model);

            var result = await _recetaService.CreateAsync(model);

            if (result.MascotaNoRegistrada) return MascotaNoRegistrada();

            if (result.HasError)
            {
                AddServiceErrors(result.Errores, result.Error);
                if (result.Errores.Count > 0) ModelState.AddModelError(string.Empty, result.Error!);
                return await FormViewAsync(model);
            }

            ShowSuccess(result.Message!);
            return RedirectToAction(nameof(Mascota), new { id = result.MascotaId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Veterinario)]
        public async Task<IActionResult> Pausar(int id, int mascotaId, string? motivo) =>
            Resultado(await _recetaService.PausarAsync(id, motivo), mascotaId);

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Veterinario)]
        public async Task<IActionResult> Reanudar(int id, int mascotaId) =>
            Resultado(await _recetaService.ReanudarAsync(id), mascotaId);

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = RolesCancelar)]
        public async Task<IActionResult> Cancelar(int id, int mascotaId, string? motivo) =>
            Resultado(await _recetaService.CancelarAsync(id, motivo), mascotaId);

        #region Auxiliares privados
        private IActionResult Resultado(RecetaResponseDto result, int mascotaId)
        {
            if (result.HasError) ShowError(result.Error!); else ShowSuccess(result.Message!);
            var id = result.MascotaId > 0 ? result.MascotaId : mascotaId;
            return id > 0 ? RedirectToAction(nameof(Mascota), new { id }) : RedirectToAction(nameof(Index));
        }

        /// <summary>Criterio 3: se pide registrar primero a la mascota.</summary>
        private IActionResult MascotaNoRegistrada()
        {
            ShowError(RecetaService.MascotaNoRegistrada);
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> LoadFormDataAsync(int mascotaId)
        {
            var mascota = await _recetaService.GetMascotaAsync(mascotaId);
            ViewBag.Mascota = mascota;
            return mascota is not null;
        }

        private async Task<IActionResult> FormViewAsync(RecetaRequestDto model)
        {
            if (!await LoadFormDataAsync(model.MascotaId)) return MascotaNoRegistrada();
            return View(nameof(Create), model);
        }
        #endregion
    }
}
