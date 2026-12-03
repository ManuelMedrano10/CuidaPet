using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Services;
using CuidapetApp.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CuidapetApp.Web.Controllers
{
    [Authorize(Roles = AppRoles.PersonalClinica)]
    public class TutoresController : AppControllerBase
    {
        private readonly ITutorService _tutorService;

        public TutoresController(ITutorService tutorService)
        {
            _tutorService = tutorService;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] TutorFilterDto filter)
        {
            ViewBag.Filter = filter;
            return View(await _tutorService.SearchAsync(filter));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var tutor = await _tutorService.GetPerfilAsync(id);

            if (tutor is null)
            {
                ShowError("El tutor solicitado no existe o no pertenece a su clínica.");
                return RedirectToAction(nameof(Index));
            }

            return View(tutor);
        }

        [HttpGet]
        public IActionResult Create() => View(new TutorRequestDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TutorRequestDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _tutorService.CreateAsync(model);

            if (result.HasError)
            {
                AddServiceErrors(result.Errores, result.Error);
                return View(model);
            }

            ShowSuccess(result.Message!);
            return RedirectToAction(nameof(Details), new { id = result.TutorId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var tutor = await _tutorService.GetPerfilAsync(id);

            if (tutor is null)
            {
                ShowError("El tutor solicitado no existe o no pertenece a su clínica.");
                return RedirectToAction(nameof(Index));
            }

            return View(TutorRequestDto.FromPerfil(tutor));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TutorRequestDto model)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid) return View(model);

            var result = await _tutorService.UpdateAsync(model);

            if (result.HasError)
            {
                AddServiceErrors(result.Errores, result.Error);
                return View(model);
            }

            ShowSuccess(result.Message!);
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
