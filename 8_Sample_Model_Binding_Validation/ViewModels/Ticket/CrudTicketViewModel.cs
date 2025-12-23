using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace _8_Sample_Model_Binding_Validation.ViewModels.Ticket
{
	public class CrudTicketViewModel : BaseViewModel
	{ 
		 
		[Display(Name = "قیمت بلیت")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "قیمت بلیت را وارد کنید")]
		[Range(0, int.MaxValue, ErrorMessage = "قیمت بلیت باید هددی بزرگتر یا مساوی صفر باشد")]
		public double Price { get; set; }

		[Display(Name = "تاریخ پرواز")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "تاریخ پرواز را مشخص کنید")]
		[FlightDateValidator("پرواز")] 
		public string FlightDate { get; set; } = string.Empty;

		[Display(Name = "تاریخ بازگشت")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "تاریخ بازگشت را مشخص کنید")]
		[FlightDateValidator("بازگشت")] 
		public string ReturnDate { get; set; } = string.Empty;

		[Required(ErrorMessage = "مسافری برای تهیه بلیت مشخص نشده است")]
		public int PassengerId { get; set; }

		[Required(ErrorMessage = "مشخصات سفر نامعتبر است")]
		public int TripId { get; set; } 
	}
}
