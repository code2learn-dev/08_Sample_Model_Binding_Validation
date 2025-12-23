using System.ComponentModel.DataAnnotations;

namespace _8_Sample_Model_Binding_Validation.ViewModels.Addressses
{
	public class DeleteAddressViewModel : BaseViewModel
	{
		[Display(Name = "کشور")]
		public string Country { get; set; } = string.Empty;
		[Display(Name = "استان")]
		public string State { get; set; } = string.Empty;
		[Display(Name = "شهر")]
		public string City { get; set; } = string.Empty;
		[Display(Name = "خیابان")]
		public string Street { get; set; } = string.Empty;
		[Display(Name = "کد پستی")]
		public string PostalCode { get; set; } = string.Empty;

		public int PassengerId { get; set; }
		
	}
}
