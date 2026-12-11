using AutoMapper.Execution;
using MVC_GymProject_1.Entities;
using System.Linq.Expressions;

namespace MVC_GYMProject_5.Repositories.Interfaces
{
	public interface IMembersRepositories
	{
		Task<IEnumerable<Members>> GetAllMembersAsync(CancellationToken ct=default);

		Task <int> AddNewMembersAsync(Members member, CancellationToken ct = default);

		Task<bool>AnyAsync(Expression<Func<Members, bool>> expression, CancellationToken ct = default);
		Task<Members?> GetMemberWithCurrentOrUpcomingMemberShip(int id, DateTime now,CancellationToken ct = default);

		Task<Members?>GetMemberByID(int id, CancellationToken ct = default);
		Task<int> UpdateExistingMemberAsync(Members member, CancellationToken ct = default);

		Task<int> DeleteExistingMemberAsync(Members member, CancellationToken ct = default);
	}
}
