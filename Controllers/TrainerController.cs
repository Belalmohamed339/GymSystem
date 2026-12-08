using GymSystem.Models.ViewModels;
using GymSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }


        public async Task<IActionResult> Index()
        {
            var trainers = await _trainerService.GetAllTrainers();
            return View(trainers);
        }

        public async Task<IActionResult> Details([FromRoute]int id)
        {
            var trainer = await _trainerService.GetTrainerById(id);
            if (trainer == null)
            {
                ViewData["ErrorMessage"] = $"Trainer with ID {id} not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id)
        {
            var trainer = await _trainerService.GetTrainerForEdit(id);
            if (trainer == null)
            {
                ViewData["ErrorMessage"] = $"Trainer with ID {id} not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, TrainerEditViewModel viewModel, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }
            var result = await _trainerService.UpdateTrainer(id, viewModel, ct);
            if (result == false)
            {
                ModelState.AddModelError(string.Empty, "Failed to update trainer. Please check the details and try again.");
                return View(viewModel);
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Create
        [HttpGet]

        public IActionResult Create()
        {
            return View();
        }

        #endregion

    }
}
