using System.ComponentModel.DataAnnotations;

namespace _8_Sample_Model_Binding_Validation.ViewModels.Trips
{
	public class CrudTripViewModel : BaseViewModel
	{ 
		[Display(Name = "نام کشور")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "نام کشور را وارد کنید")]
		[StringLength(100, MinimumLength = 2, ErrorMessage = "نام کشور باید بین 2 تا 200 حرف باشد")]
		public string Country { get; set; } = string.Empty;

		[Display(Name = "نام استان")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "نام استان را وارد کنید")]
		[StringLength(100, MinimumLength = 2, ErrorMessage = "نام استان باید بین 2 تا 200 حرف باشد")]
		public string State { get; set; } = string.Empty;

		[Display(Name = "نام شهر")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "نام شهر را وارد کنید")]
		[StringLength(100, MinimumLength = 2, ErrorMessage = "نام شهر باید بین 2 تا 200 حرف باشد")]
		public string City { get; set; } = string.Empty;
	}
}
