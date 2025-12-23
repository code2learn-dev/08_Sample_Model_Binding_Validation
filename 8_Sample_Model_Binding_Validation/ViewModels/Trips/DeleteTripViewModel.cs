using System.ComponentModel.DataAnnotations;

namespace _8_Sample_Model_Binding_Validation.ViewModels.Trips
{
	public class DeleteTripViewModel : BaseViewModel
	{
		[Display(Name = "نام کشور")]
		public string Country { get; set; } = string.Empty;
		[Display(Name = "نام استان")]
		public string State { get; set; } = string.Empty;
		[Display(Name = "نام شهر")]
		public string City { get; set; } = string.Empty;
	}
}
