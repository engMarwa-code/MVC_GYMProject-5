using AutoMapper.Execution;
using Microsoft.EntityFrameworkCore;
using MVC_GymProject_1.Context;
using MVC_GymProject_1.Entities;
using MVC_GYMProject_5.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_GYMProject_5.Repositories.Classes
{
	public class TrainerRepositories : ITrainerRepositories
	{
		private readonly GYMDBContext _context;

		public TrainerRepositories(GYMDBContext context)
		{
			_context = context;
		}
		public async Task<int> AddNewTrainerAsync(Trainers trainer, CancellationToken ct = default)
		{
			_context.Trainers.Add(trainer);
			return await SaveAsync(ct);
		}

		public async Task<bool> AnyAsync(Expression<Func<Trainers, bool>> expression, CancellationToken ct = default)
		{
			return await _context.Trainers.AsNoTracking().AnyAsync(expression, ct);
		}

		public async Task<int> DeleteExistingTrainerAsync(Trainers trainer, CancellationToken ct = default)
		{
			_context.Trainers.Remove(trainer);
			return await SaveAsync(ct);
		}

		public async Task<IEnumerable<Trainers>> GetAllTrainersAsync(CancellationToken ct = default)
		{
			return await _context.Trainers.ToListAsync(ct);
		}

		public async Task<Trainers?> GetTrainerByID(int id, CancellationToken ct = default)
		{
			return await _context.Trainers.FindAsync(id, ct);
		}

		public async Task<Trainers?> GetTrainerWithCurrentOrUpcomingSessions(int id, DateTime now, CancellationToken ct = default)
		=> await _context.Trainers.AsNoTracking()
			.Include(m => m.Sessions
			.Where(mp => mp.EndTime> now)
			.OrderBy(mp => mp.StartTime).Take(1))
			.FirstOrDefaultAsync(m => m.Id == id, ct);

		public async Task<int> UpdateExistingTrainerAsync(Trainers trainer, CancellationToken ct = default)
		{
			_context.Trainers.Update(trainer);
			return await SaveAsync(ct);
		}

		private async Task<int> SaveAsync(CancellationToken ct)
		{
			try
			{
				return await _context.SaveChangesAsync(ct);
			}


			catch (DbUpdateException ex)
			{

				return 0;
			}

		}
	}
}
