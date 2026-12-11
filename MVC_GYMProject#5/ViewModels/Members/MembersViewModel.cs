using MVC_GymProject_1.Entities;

namespace MVC_GYMProject_5.ViewModels.Members
{
	public class MembersViewModel
	{
		public int Id { get; set; }
		public string fullName { get; set; } = null!;
		public string email { get; set; } = null!;

		public string phone { get; set; } = null!;

		public string Gender { get; set; } = null!;
	}
}
