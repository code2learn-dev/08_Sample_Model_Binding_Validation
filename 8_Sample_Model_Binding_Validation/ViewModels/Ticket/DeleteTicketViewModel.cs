using System.ComponentModel.DataAnnotations;

namespace _8_Sample_Model_Binding_Validation.ViewModels.Ticket
{
	public class DeleteTicketViewModel : BaseViewModel
	{
		#region Passenger
		[Display(Name = "نام مسافر")]
		public string PassengerName { get; set; } = string.Empty;

		[Display(Name = "کد ملی مسافر")]
		public string PassengerNationaCode { get; set; } = string.Empty;

		public string PassengerImage { get; set; } = string.Empty;

		[Display(Name = "نام پدر")]
		public string FatherName { get; set; } = string.Empty; 
		#endregion


		#region Trip
		[Display(Name = "کشور")]
		public string Country { get; set; } = string.Empty;
		[Display(Name = "استان")]
		public string State { get; set; } = string.Empty;
		[Display(Name = "شهر")]
		public string City { get; set; } = string.Empty;
		#endregion


		#region Trip
		[Display(Name = "قیمت بلیت")]
		public double Price { get; set; }

		[Display(Name = "تاریخ پرواز")]
		public string FlightDate { get; set; } = string.Empty;

		[Display(Name = "تاریخ بازگشت")]
		public string ReturnDate { get; set; } = string.Empty;

		public int PassengerId { get; set; }
		public int TripId { get; set; } 
		#endregion
	}
}
