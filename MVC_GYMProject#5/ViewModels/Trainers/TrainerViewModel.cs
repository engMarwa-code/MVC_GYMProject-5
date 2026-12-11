using MVC_GymProject_1.Entities;

namespace MVC_GYMProject_5.ViewModels.Trainers
{
	public class TrainerViewModel
	{
		public int Id { get; set; }
		public string fullName { get; set; } = null!;
		public string email { get; set; } = null!;

		public string phone { get; set; } = null!;

		public string Speciality { get; set; } = null!;

		public string Address { get; set; } = null!;

		public DateTime HireDate { get; set; }

	}
}
