using System.ComponentModel.DataAnnotations;

namespace _8_Sample_Model_Binding_Validation.ViewModels.Addressses
{
	public class CrudAddressViewModel : BaseViewModel
	{ 
		[Display(Name = "کشور")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "نام کشور را وارد کنید")]
		[StringLength(200, MinimumLength = 2, ErrorMessage = "نام کشور را وارد کنید ")]
		public string Country { get; set; } = string.Empty;
		
		[Display(Name = "استان")]
		[Required(ErrorMessage = "وارد کردن استان الزامی است.")]
		[StringLength(200, MinimumLength = 2, ErrorMessage = "طول استان باید حداقل {2} کاراکتر باشد.")]
		public string State { get; set; } = string.Empty;

		[Display(Name = "شهر")]
		[Required(ErrorMessage = "وارد کردن شهر الزامی است.")]
		[StringLength(200, MinimumLength = 2, ErrorMessage = "طول شهر باید حداقل {2} کاراکتر باشد.")]
		public string City { get; set; } = string.Empty;

		[Display(Name = "خیابان")]
		[Required(ErrorMessage = "وارد کردن خیابان الزامی است.")]
		[StringLength(500, MinimumLength = 2, ErrorMessage = "طول خیابان باید بین {2} تا {1} کاراکتر باشد.")]
		public string Street { get; set; } = string.Empty;

		[Display(Name = "کد پستی")]
		[Required(ErrorMessage = "وارد کردن کد پستی الزامی است.")]
		[DataType(DataType.PostalCode)]
		[RegularExpression(@"^\d{10}$", ErrorMessage = "کد پستی باید شامل 10 رقم باشد.")]
		public string PostalCode { get; set; } = string.Empty;

		[Required(ErrorMessage = "شناسه مسافر الزامی است.")]
		[Range(1, int.MaxValue, ErrorMessage = "شناسه مسافر نامعتبر است.")]
		public int PassengerId { get; set; }
	}
}
