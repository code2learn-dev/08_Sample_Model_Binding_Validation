namespace _8_Sample_Model_Binding_Validation.ViewModels.Addressses
{
	public class PassengerAddressListViewModel : BaseViewModel
	{ 
		public string FullName { get; set; } = string.Empty;
		public string NationalCode { get; set; } = string.Empty;
		public string Image { get; set; } = string.Empty;
		public string FatherName { get; set; } = string.Empty;

		public IReadOnlyList<AddressItemViewModel>? AddressList { get; set; }
	}
}
