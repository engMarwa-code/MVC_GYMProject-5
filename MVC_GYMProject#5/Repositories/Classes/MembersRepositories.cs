using AutoMapper.Execution;
using Microsoft.EntityFrameworkCore;
using MVC_GymProject_1.Context;
using MVC_GymProject_1.Entities;
using MVC_GYMProject_5.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_GYMProject_5.Repositories.Classes
{
	public class MembersRepositories : IMembersRepositories
	{
		private readonly GYMDBContext _context;

		public MembersRepositories(GYMDBContext context)
		{
			_context = context;
		}

		public async Task<int> AddNewMembersAsync(Members member, CancellationToken ct = default)
		{
			_context.Members.Add(member);
			return await SaveAsync(ct);
		}

		public Task<bool> AnyAsync(Expression<Func<Members, bool>> expression, CancellationToken ct = default)
		=> _context.Members.AsNoTracking().AnyAsync(expression, ct);

		public async Task<IEnumerable<Members>> GetAllMembersAsync(CancellationToken ct)
		{
			return await _context.Members.ToListAsync(ct);
		}

	

		public async Task<Members?> GetMemberWithCurrentOrUpcomingMemberShip(int id, DateTime now, CancellationToken ct = default)

			=> await _context.Members.AsNoTracking()
			.Include(m => m.MemberShipsatMember
			.Where(mp => mp.EndDate > now)
			.OrderBy(mp => mp.StartDate).Take(1))
			.ThenInclude(mp => mp.Plan)
			.FirstOrDefaultAsync(m => m.Id == id, ct);

		public async Task<Members?> GetMemberByID(int id, CancellationToken ct = default)
		{
			return await _context.Members.FindAsync([id], ct);
		}
		public async Task<int> UpdateExistingMemberAsync(Members member, CancellationToken ct = default)
		{
			_context.Members.Update(member);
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

		public async Task<int> DeleteExistingMemberAsync(Members member, CancellationToken ct = default)
		{
			_context.Members.Remove(member);
			return await SaveAsync(ct);
		}
	}
}
