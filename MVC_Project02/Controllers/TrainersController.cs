using Microsoft.AspNetCore.Mvc;
using MVC_Project02.Services.Interfaces;
using MVC_Project02.ViewModel.Trainers;

namespace MVC_Project02.Controllers
{
    public class TrainersController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainersController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerByIdAsync(id, ct);
            if (trainer is null) return NotFound();

            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            bool created = await _trainerService.CreateTrainerAsync(model, ct);
            if (!created)
            {
                ModelState.AddModelError(string.Empty, "Email or Phone already exists.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var model = await _trainerService.GetTrainerForUpdateAsync(id, ct);
            if (model is null) return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            bool updated = await _trainerService.UpdateTrainerAsync(model, ct);
            if (!updated)
            {
                ModelState.AddModelError(string.Empty, "Could not update trainer. Email or Phone may already be in use.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var deleted = await _trainerService.DeleteTrainerAsync(id, ct);
            if (deleted)
                TempData["Success"] = "Trainer deleted successfully.";
            else
                TempData["Error"] = "Could not delete trainer (may be assigned to active sessions).";

            return RedirectToAction(nameof(Index));
        }
    }
}