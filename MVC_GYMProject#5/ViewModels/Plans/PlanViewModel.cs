namespace MVC_GYMProject_5.ViewModels.Plans
{
	public class PlanViewModel
	{
		public int ID { get; set; }
		public string Name { get; set; } = null!;
		public string Description { get; set; } = null!;

		public int DurationDates { get; set; }

		public decimal Price { get; set; }

		public bool IsActive { get; set; }

	}
}
