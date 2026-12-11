using MVC_GymProject_1.Entities;
using MVC_GYMProject_5.ViewModels.Members;

namespace MVC_GYMProject_5.Services.Interfaces
{
	public interface IMembersServices
	{
		Task<IEnumerable<MembersViewModel>> ShowAllMembers(CancellationToken ct=default);

		Task<bool> AddMember(CreateMemberViewModel createViewModel, CancellationToken ct = default);

		Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default);

		Task<MembersViewModel?> GetMemberByIDAsync(int memberId, CancellationToken ct = default);
		Task<bool> UpdateMemberAsync(int memberId, UpdateMemberViewModel updateViewModel, CancellationToken ct = default);

		Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct = default);
	}
}
