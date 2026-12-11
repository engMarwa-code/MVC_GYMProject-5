using AutoMapper;
using MVC_GymProject_1.Entities;
using MVC_GYMProject_5.ViewModels.Members;
using MVC_GYMProject_5.ViewModels.Trainers;
namespace MVC_GYMProject_5.Profiles
{
	public class ProfilesMapping:Profile
	{
		public ProfilesMapping()
		{
			MapMembers();
			MapTrainers();
		}
		private void MapMembers()
		{   //mapping from Members to MembersViewModel 
			CreateMap<Members, MembersViewModel>()
			.ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

			//mapping from members to MemberDetailsViewModel
			CreateMap<Members, MemberDetailsViewModel>()
			.ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber}-{s.Address.street}-{s.Address.city}"))
			.ForMember(d => d.PlanName, o => o.MapFrom(s => s.MemberShipsatMember.Select(mp => mp.Plan.Name)))
			.ForMember(d => d.MemberShipStartDate, o => o.MapFrom(s => s.MemberShipsatMember.Any() ? s.MemberShipsatMember.First()
			.StartDate.ToShortDateString() : null))
			.ForMember(d => d.MemberShipEndDate, o => o.MapFrom(s => s.MemberShipsatMember.Any()
			? s.MemberShipsatMember.First().EndDate.ToShortDateString() : null))
			.ForMember(d => d.MemberShipStatus, o => o.Ignore());

			//From createmodel to members
			CreateMap<CreateMemberViewModel, Members>()
			.ForMember(d=>d.Address,o=>o.MapFrom(s=> new Address
			{
				BuildingNumber = s.BuildingNumber,
				street = s.street,
				city = s.city
			}));

			//From Updatemodel to members
			CreateMap<UpdateMemberViewModel, Members>()
			.ForMember(d => d.Address, o => o.MapFrom(s => new Address
			{
				BuildingNumber = s.BuildingNumber,
				street = s.street,
				city = s.city
			}));
		}

		private void MapTrainers()
		{
			//mapping from Trainer to TrainerViewModel 
			CreateMap<Trainers, TrainerViewModel>()
			.ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Speciality.ToString()))
			.ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber}-{s.Address.street}-{s.Address.city}"));

			//mapping from trainer to TrainerDetailsViewModel
			CreateMap<Trainers, TrainerDetailsViewModel>()
			.ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber}-{s.Address.street}-{s.Address.city}"))
			.ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
			.ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString()))
			.ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToString()));

				//From createmodel to Trainer
			CreateMap<CreateTrainerViewModel, Trainers>()
			.ForMember(d => d.Address, o => o.MapFrom(s => new Address
			{
				BuildingNumber = s.BuildingNumber,
				street = s.street,
				city = s.city
			}));

			//From Updatemodel to Trainer
			CreateMap<UpdateTrainerViewModel, Trainers>()
			.ForMember(d => d.Address, o => o.MapFrom(s => new Address
			{
				BuildingNumber = s.BuildingNumber,
				street = s.street,
				city = s.city
			}));

			//From  Trainer to Updatemodel 
			CreateMap<Trainers, UpdateTrainerViewModel>()
			.ForMember(d=>d.BuildingNumber, o=>o.MapFrom(s=>s.Address.BuildingNumber))
			.ForMember(d=>d.street, o=>o.MapFrom(s=>s.Address.street))
			.ForMember(d=>d.city, o=>o.MapFrom(s=>s.Address.city));
		}
	}
}
