using _8_Sample_Model_Binding_Validation.Validators;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace _8_Sample_Model_Binding_Validation.ViewModels.Passengers
{
	public class CreatePassengerViewModel : BaseViewModel
	{
		[Display(Name = "نام مسافر")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "تام مسافر را وارد کنید")]
		[StringLength(200, MinimumLength = 2, ErrorMessage = "نام مسافر باید بین 2 تا 200 حرف باشد")]
		public string FirstName { get; set; } = string.Empty;

		[Display(Name = "نام خانوادگی مسافر")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "تام مسافر را وارد کنید")]
		[StringLength(200, MinimumLength = 2, ErrorMessage = "نام مسافر باید بین 2 تا 200 حرف باشد")]
		public string LastName { get; set; } = string.Empty;

		[Display(Name = "کد ملی مسافر")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "کد ملی مسافر را وارد کنید")]
		[RegularExpression(@"^(\d{10})$", ErrorMessage = "کد ملی باید یک عدد 10 رقمی باشد")]
		[Remote("SearchByNationCode", "Passengers", ErrorMessage = "کد ملی قبلا ثبت شده است")] 
		public string NationalCode { get; set; } = string.Empty;

		[Display(Name = "سن مسافر")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "سن مسافر را وارد کنید")]
		[Range(2, 70, ErrorMessage = "سن مصافر باید بین 2 تا 70 باشد")]
		public int Age { get; set; }

		[Display(Name = "تصویر مسافر")] 
		[MaxLength(200, ErrorMessage = "تصویر انتخابی نباید بیش از 200 حرف باشد")]
		public string Image { get; set; } = string.Empty;

		[FileValidator(5, ".jpg", ".png", ".jpeg")]
		public IFormFile? File { get; set; }

		[Display(Name = "نام پدر")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "سن پدر را وارد کنید")]
		[StringLength(200, MinimumLength = 2, ErrorMessage = "نام پدر را وارد کنید")]
		public string FatherFirstName { get; set; } = string.Empty;

	}
}
