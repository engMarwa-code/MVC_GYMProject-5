using MVC_GymProject_1.Entities;
using System.Linq.Expressions;

namespace MVC_GYMProject_5.Repositories.Interfaces
{
	public interface ITrainerRepositories
	{
		Task<IEnumerable<Trainers>> GetAllTrainersAsync(CancellationToken ct = default);

		Task<int> AddNewTrainerAsync(Trainers trainer, CancellationToken ct = default);

		Task<bool> AnyAsync(Expression<Func<Trainers, bool>> expression, CancellationToken ct = default);
		Task<Trainers?> GetTrainerWithCurrentOrUpcomingSessions(int id, DateTime now, CancellationToken ct = default);

		Task<Trainers?> GetTrainerByID(int id, CancellationToken ct = default);
		Task<int> UpdateExistingTrainerAsync(Trainers trainer, CancellationToken ct = default);

		Task<int> DeleteExistingTrainerAsync(Trainers trainer, CancellationToken ct = default);
	}
}
