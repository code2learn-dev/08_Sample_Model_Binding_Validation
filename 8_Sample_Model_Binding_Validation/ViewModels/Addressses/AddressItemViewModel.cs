namespace _8_Sample_Model_Binding_Validation.ViewModels.Addressses
{
	public class AddressItemViewModel : BaseViewModel
	{
		public string Country { get; set; } = string.Empty;
		public string State { get; set; } = string.Empty;
		public string City { get; set; } = string.Empty;
		public string Street { get; set; } = string.Empty;
		public string PostalCode { get; set; } = string.Empty;
		public int PassengerId { get; set; }
	}
}
