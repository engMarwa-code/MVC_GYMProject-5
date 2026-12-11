using MVC_GymProject_1.Entities;
using System.ComponentModel.DataAnnotations;

namespace MVC_GYMProject_5.ViewModels.Trainers
{
	public class CreateTrainerViewModel
	{
		[Display(Name = "Name")]
		[Required(ErrorMessage = "The Name is required.")]
		[StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters.")]
		[RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "Name can only contain letters and spaces.")]
		public string fullName { get; set; } = null!;

		[Required(ErrorMessage = "Email is required.")]
		[StringLength(100, ErrorMessage = "Email can't be longer than 100 characters.")]
		[EmailAddress(ErrorMessage = "Invalid email format.")]
		[DataType(DataType.EmailAddress)]
		public string email { get; set; } = null!;

		[Required(ErrorMessage = "Phone Number is required.")]
		[RegularExpression(@"^(010|015|012|011)\d{8}$", ErrorMessage = "Invalid phone number format.")]
		[DataType(DataType.PhoneNumber)]
		public string phone { get; set; } = null!;


		[Required(ErrorMessage = "Date Of Birth is required.")]
		[DataType(DataType.Date)]
		[Display(Name = "Date Of Birth")]

		public DateOnly DateOfBirth { get; set; }

		[Required(ErrorMessage = "Gender is required.")]
		[EnumDataType(typeof(Gender), ErrorMessage = "Gender is required")]
		public Gender Gender { get; set; }

		[Required(ErrorMessage = "Street is required.")]
		[StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 150 characters.")]
		[RegularExpression("^[a-zA-Z0-9 ]+$", ErrorMessage = "Street can only contain letters and spaces and Numbers")]
		public string street { get; set; } = null!;

		[Required(ErrorMessage = "City is required.")]
		[StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters.")]
		[RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "City can only contain letters and spaces.")]
		public string city { get; set; } = null!;

		[Required(ErrorMessage = "Building Number is required.")]
		[Display(Name = "Building No")]
		[Range(1, 9000, ErrorMessage = "Building Number must be a positive integer.")]
		public int BuildingNumber { get; set; }


		public Speciality Speciality { get; set; }

		//public DateTime JoinDate { get; set; }

		//public string Photo { get; set; } = null!;
	}
}
