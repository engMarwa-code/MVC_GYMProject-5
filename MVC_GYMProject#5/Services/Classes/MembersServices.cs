using AutoMapper;
using AutoMapper.Execution;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MVC_GymProject_1.Entities;
using MVC_GymProject_1.Repositories.Interfaces;
using MVC_GYMProject_5.Repositories.Interfaces;
using MVC_GYMProject_5.Services.Interfaces;
using MVC_GYMProject_5.ViewModels.Members;

namespace MVC_GYMProject_5.Services.Classes
{
	public class MembersServices : IMembersServices
	{
		private readonly IMembersRepositories _membersRepository;
		private readonly IMapper _mapper;
		private readonly IMemberShipRepository _memberShipRepository;

		public MembersServices(IMembersRepositories membersRepository, IMapper mapper, IMemberShipRepository memberShipRepository)
		{
			_membersRepository = membersRepository;
			_mapper = mapper;
			_memberShipRepository = memberShipRepository;
		}

		public async Task<bool> AddMember(CreateMemberViewModel createViewModel, CancellationToken ct = default)
		{
			var IsOldEnough=createViewModel.DateOfBirth<=DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
			if(!IsOldEnough) return false;
			if(await _membersRepository.AnyAsync(m => m.email == createViewModel.email, ct)) return false;
			if (await _membersRepository.AnyAsync(m => m.phone == createViewModel.phone, ct)) return false;

			var member =  _mapper.Map<Members>(createViewModel);
			
			return await _membersRepository.AddNewMembersAsync(member, ct)>0;
			
		}

	

		public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
		{
			var now = DateTime.UtcNow;

			var member = await _membersRepository.GetMemberWithCurrentOrUpcomingMemberShip(memberId, now, ct);
			if (member is null) return null;

			var viewModel = _mapper.Map<MemberDetailsViewModel>(member);

			var memberShip = member.MemberShipsatMember.FirstOrDefault();
			if (memberShip is not null)
				viewModel.MemberShipStatus = memberShip.StartDate <= now ? "Active" : "UpComing";

			return viewModel;
			
		}

		public async Task<IEnumerable<MembersViewModel>> ShowAllMembers(CancellationToken ct = default)
		{
			
			var members=await _membersRepository.GetAllMembersAsync(ct);
			return _mapper.Map<IEnumerable<Members>, IEnumerable<MembersViewModel>>(members);
		}


		public async Task<MembersViewModel?> GetMemberByIDAsync(int memberId, CancellationToken ct = default)
		{
			var member = await _membersRepository.GetMemberByID(memberId, ct);
			if (member is null )
				return null;

			return _mapper.Map<MembersViewModel>(member);
		}
		public async Task<bool> UpdateMemberAsync(int id,UpdateMemberViewModel updateViewModel, CancellationToken ct = default)
		{
			var IsOldEnough = updateViewModel.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
			if (!IsOldEnough) return false;

			var checkExistingMember = await _membersRepository.GetMemberByID(id, ct);
			if (checkExistingMember is null)
				return false;

			if (await _membersRepository.AnyAsync(m => m.email == updateViewModel.email && m.Id != id, ct)) return false;
			if (await _membersRepository.AnyAsync(m => m.phone == updateViewModel.phone && m.Id != id, ct)) return false;

			var member = _mapper.Map<Members>(updateViewModel);

			return await _membersRepository.UpdateExistingMemberAsync(member, ct) > 0;
		}

		public async Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct = default)
		{
			var member = await _membersRepository.GetMemberByID(memberId, ct);
			if (member is null) return false;

			if(await _memberShipRepository.AnyAsync(ms => ms.MemberId == memberId &&ms.EndDate > DateTime.UtcNow, ct))
				return false;
			

			return await _membersRepository.DeleteExistingMemberAsync(member, ct) > 0;
		}

	}
}
