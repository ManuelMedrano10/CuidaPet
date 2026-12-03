using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Services;
using CuidapetApp.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CuidapetApp.Web.Controllers
{
    [Authorize(Roles = AppRoles.PersonalClinica)]
    public class MascotasController : AppControllerBase
    {
        private const string TutoresRuta = "Tutores";

        private readonly IMascotaService _mascotaService;
        private readonly ITutorService _tutorService;

        public MascotasController(IMascotaService mascotaService, ITutorService tutorService)
        {
            _mascotaService = mascotaService;
            _tutorService = tutorService;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int tutorId)
        {
            if (!await LoadFormDataAsync(tutorId))
            {
                ShowError("No se puede registrar una mascota sin un tutor registrado en la clínica.");
                return RedirectToAction(nameof(Index), TutoresRuta);
            }

            return View(new MascotaRequestDto { TutorId = tutorId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MascotaRequestDto model)
        {
            if (!ModelState.IsValid)
            {
                return await FormViewAsync(model);
            }

            var result = await _mascotaService.CreateAsync(model);

            if (result.HasError)
            {
                AddServiceErrors(result.Errores, result.Error);
                return await FormViewAsync(model);
            }

            ShowSuccess(result.Message!);
            return RedirectToAction("Details", TutoresRuta, new { id = result.TutorId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var mascota = await _mascotaService.GetByIdAsync(id);

            if (mascota is null)
            {
                ShowError("La mascota solicitada no existe o no pertenece a su clínica.");
                return RedirectToAction(nameof(Index), TutoresRuta);
            }

            await LoadFormDataAsync(mascota.TutorId);
            return View(MascotaRequestDto.FromListItem(mascota));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MascotaRequestDto model)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                return await FormViewAsync(model);
            }

            var result = await _mascotaService.UpdateAsync(model);

            if (result.HasError)
            {
                AddServiceErrors(result.Errores, result.Error);
                return await FormViewAsync(model);
            }

            ShowSuccess(result.Message!);
            return RedirectToAction("Details", TutoresRuta, new { id = result.TutorId });
        }

        [HttpGet]
        public IActionResult Index() => RedirectToAction(nameof(Index), TutoresRuta);

        #region Auxiliares privados
        private async Task<bool> LoadFormDataAsync(int tutorId)
        {
            var tutor = tutorId > 0 ? await _tutorService.GetPerfilAsync(tutorId) : null;

            ViewBag.Tutor = tutor;
            ViewBag.Especies = Enum.GetValues<EspecieMascota>();

            return tutor is not null;
        }
        private async Task<IActionResult> FormViewAsync(MascotaRequestDto model)
        {
            if (!await LoadFormDataAsync(model.TutorId))
            {
                ShowError("No se puede registrar una mascota sin un tutor registrado en la clínica.");
                return RedirectToAction(nameof(Index), TutoresRuta);
            }

            return View(model);
        }
        #endregion
    }
}
