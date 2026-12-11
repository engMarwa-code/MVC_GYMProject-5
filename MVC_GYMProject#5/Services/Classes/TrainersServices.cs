using AutoMapper;
using AutoMapper.Execution;
using MVC_GymProject_1.Entities;
using MVC_GymProject_1.Repositories.Classes;
using MVC_GymProject_1.Repositories.Interfaces;
using MVC_GYMProject_5.Repositories.Interfaces;
using MVC_GYMProject_5.Services.Interfaces;
using MVC_GYMProject_5.ViewModels.Members;
using MVC_GYMProject_5.ViewModels.Trainers;

namespace MVC_GYMProject_5.Services.Classes
{
	public class TrainersServices : ITrainerServices
	{

		private readonly ITrainerRepositories _trainerRepositories;
		private readonly IMapper _mapper;
		

		public TrainersServices(ITrainerRepositories trainerRepositories, IMapper mapper)
		{
			_trainerRepositories = trainerRepositories;
			_mapper = mapper;
		}

		public async Task<bool> AddTrainer(CreateTrainerViewModel createViewModel, CancellationToken ct = default)
		{
			var IsOldEnough = createViewModel.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
			if (!IsOldEnough) return false;
			if (await _trainerRepositories.AnyAsync(t => t.email == createViewModel.email, ct)) return false;
			if (await _trainerRepositories.AnyAsync(t => t.phone == createViewModel.phone, ct)) return false;

			var trainer = _mapper.Map<Trainers>(createViewModel);

			return await _trainerRepositories.AddNewTrainerAsync(trainer, ct) > 0;
		}

		public async Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct = default)
		{
			var trainer = await _trainerRepositories.GetTrainerByID(trainerId, ct);
			if (trainer is null) return false;

			//if (await _trainerRepositories.AnyAsync(ms => ms.Id == trainerId , ct))
				//return false;


			return await _trainerRepositories.DeleteExistingTrainerAsync(trainer, ct) > 0;
		}

		public async Task<TrainerViewModel?> GetTrainerByIDAsync(int trainerId, CancellationToken ct = default)
		{
			var trainer = await _trainerRepositories.GetTrainerByID(trainerId, ct);
			if (trainer is null)
				return null;

			return _mapper.Map<TrainerViewModel>(trainer);
		}

		public async Task<UpdateTrainerViewModel?> GetTrainerByIDToUpdateAsync(int trainerId, CancellationToken ct = default)
		{
			var trainer = await _trainerRepositories.GetTrainerByID(trainerId, ct);
			if (trainer is null)
				return null;

			return _mapper.Map<UpdateTrainerViewModel>(trainer);
		}

		public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
		{
			var now = DateTime.UtcNow;

			var trainer = await _trainerRepositories.GetTrainerWithCurrentOrUpcomingSessions(trainerId, now, ct);
			if (trainer is null) return null;

			var viewModel = _mapper.Map<TrainerDetailsViewModel>(trainer);

			return viewModel;
		}


		public async Task<IEnumerable<TrainerViewModel>> ShowAllTrainer(CancellationToken ct = default)
		{
			var trainer = await _trainerRepositories.GetAllTrainersAsync(ct);
			return _mapper.Map<IEnumerable<Trainers>, IEnumerable<TrainerViewModel>>(trainer);
		}

		public async Task<bool> UpdateTrainerAsync(int trainerId, UpdateTrainerViewModel updateViewModel, CancellationToken ct = default)
		{
			var IsOldEnough = updateViewModel.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
			if (!IsOldEnough) return false;

			//var checkExistingMember = await  _trainerRepositories.GetTrainerByID(trainerId, ct);
			//if (checkExistingMember is null)
			//	return false;

			if (await _trainerRepositories.AnyAsync(t => t.email == updateViewModel.email && t.Id != trainerId, ct)) return false;
			if (await _trainerRepositories.AnyAsync(t => t.phone == updateViewModel.phone && t.Id != trainerId, ct)) return false;

			var trainer = _mapper.Map<Trainers>(updateViewModel);

			return await _trainerRepositories.UpdateExistingTrainerAsync(trainer, ct) > 0;
		}
	}
}
