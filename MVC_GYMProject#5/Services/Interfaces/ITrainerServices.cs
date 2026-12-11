using MVC_GYMProject_5.ViewModels.Trainers;

namespace MVC_GYMProject_5.Services.Interfaces
{
	public interface ITrainerServices
	{
		Task<IEnumerable<TrainerViewModel>> ShowAllTrainer(CancellationToken ct = default);

		Task<bool> AddTrainer(CreateTrainerViewModel createViewModel, CancellationToken ct = default);

		Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default);

		Task<TrainerViewModel?> GetTrainerByIDAsync(int trainerId, CancellationToken ct = default);

		Task<UpdateTrainerViewModel?> GetTrainerByIDToUpdateAsync(int trainerId, CancellationToken ct = default);
		Task<bool> UpdateTrainerAsync(int trainerId, UpdateTrainerViewModel updateViewModel, CancellationToken ct = default);

		Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct = default);
	}
}
