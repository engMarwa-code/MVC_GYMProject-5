using MVC_GymProject_1.Entities;

namespace MVC_GYMProject_5.ViewModels.Trainers
{
	public class TrainerDetailsViewModel:TrainerViewModel
	{
		public string DateOfBirth { get; set; } = null!;

		public DateTime HireDate { get; set; }

		public Gender Gender { get; set; }
		public string Address { get; set; } = null!;
		


	}
}
