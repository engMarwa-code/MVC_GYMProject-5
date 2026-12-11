namespace MVC_GYMProject_5.ViewModels.Members
{
	public class MemberDetailsViewModel : MembersViewModel
	{
		public string DateOfBirth { get; set; } = null!;
		public string Address { get; set; } = null!;
		public string? PlanName{ get; set; } = null!;
		public string? MemberShipStatus { get; set; } = null!;
		public string? MemberShipStartDate { get; set; } = null!;
		public string? MemberShipEndDate{ get; set; } = null!;

	}
}
