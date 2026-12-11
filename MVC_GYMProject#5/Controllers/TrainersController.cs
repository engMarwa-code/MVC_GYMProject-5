using Microsoft.AspNetCore.Mvc;
using MVC_GYMProject_5.Services.Interfaces;
using MVC_GYMProject_5.ViewModels.Members;
using MVC_GYMProject_5.ViewModels.Trainers;

namespace MVC_GYMProject_5.Controllers
{
	public class TrainersController : Controller
	{
		private readonly ITrainerServices _trainerService;

		public TrainersController(ITrainerServices trainerService)
		{
			_trainerService = trainerService;
		}
		public async Task<IActionResult> Index(CancellationToken ct)
		{
			var Trainer = await _trainerService.ShowAllTrainer(ct);
			return View(Trainer);
		}

		#region Create Trainer
		[HttpGet, ActionName("Create")]
		public IActionResult CreateTrainer()
			=> View();


		[HttpPost, ActionName("Create")]
		public async Task<IActionResult> CreateTrainer(CreateTrainerViewModel createViewModel, CancellationToken ct)
		{
			if (!ModelState.IsValid)
				return View(createViewModel);

			if (!await _trainerService.AddTrainer(createViewModel, ct))
			{
				TempData["ErrorMessage"] = "Failed to add trainer";
				return View(createViewModel);

			}
			else
			{
				TempData["SuccessMessage"] = "Trainer added successfully";
				return RedirectToAction(nameof(Index));

			}
		}
		#endregion

		[ActionName("Details")]
		public async Task<IActionResult> TrainerDetails(int id, CancellationToken ct)
		{
			var trainerDetails = await _trainerService.GetTrainerDetailsAsync(id, ct);
			if (trainerDetails is null)
			{
				TempData["ErrorMessage"] = "Trainer not found";
				return RedirectToAction(nameof(Index));

			}

			return View(trainerDetails);

		}

		#region Update Trainer
		[HttpGet, ActionName("Edit")]
		public async Task<IActionResult> UpdateTrainer(int id, CancellationToken ct)
		{
			var trainerDetails = await _trainerService.GetTrainerByIDToUpdateAsync(id, ct);
			
			if (trainerDetails is null)
			{
				TempData["ErrorMessage"] = "Trainer not found";
				return RedirectToAction(nameof(Index));

			}

			return View(trainerDetails);

		}

		[HttpPost, ActionName("Edit")]
		public async Task<IActionResult> UpdateTrainer([FromRoute] int id, UpdateTrainerViewModel updateViewModel, CancellationToken ct)
		{
			if (!ModelState.IsValid)
				return View(updateViewModel);

			if (!await _trainerService.UpdateTrainerAsync(id, updateViewModel, ct))
			{
				ModelState.AddModelError(string.Empty, "Trainer Failed TO Update");
				return View(updateViewModel);
			}
			else
			{
				TempData["SuccessMessage"] = "Trainer updated successfully";
				return RedirectToAction(nameof(Index));
			}
		}

		#endregion

		#region Delete Trainer
		[HttpGet, ActionName("Delete")]
		public async Task<IActionResult> DeleteTrainer(int id, CancellationToken ct)
		{
			var trainer = await _trainerService.GetTrainerByIDAsync(id, ct);
			if (trainer is null)
			{
				TempData["ErrorMessage"] = "Trainer not found";
				return RedirectToAction(nameof(Index));
			}

			return View(trainer);
		}

		[HttpPost, ActionName("DeleteConfirmed")]
		public async Task<IActionResult> ConfirmDeleteTrainer(int id, CancellationToken ct)
		{
			if (!await _trainerService.DeleteTrainerAsync(id, ct))
			{
				TempData["ErrorMessage"] = "Failed to delete trainer";
			}
			else
			{
				TempData["SuccessMessage"] = "Trainer deleted successfully";
			}

			return RedirectToAction(nameof(Index));
		}
		#endregion
	}
}
