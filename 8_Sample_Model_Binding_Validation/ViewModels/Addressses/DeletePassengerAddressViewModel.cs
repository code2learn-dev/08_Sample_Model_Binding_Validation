namespace _8_Sample_Model_Binding_Validation.ViewModels.Addressses
{
	public class DeletePassengerAddressViewModel : BaseViewModel
	{
		public string FirstName { get; set; } = string.Empty;
		public string LastName { get; set; } = string.Empty;
		public string NationalCode { get; set; } = string.Empty;
		public string Image { get; set; } = string.Empty;
		public string FatherName { get; set; } = string.Empty;

		public DeleteAddressViewModel? Address { get; set; }
	}
}
