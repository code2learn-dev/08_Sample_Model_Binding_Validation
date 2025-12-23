namespace _8_Sample_Model_Binding_Validation.Models
{
	public class Address
	{
		public int Id { get; set; }
		public string Country { get; set; } = string.Empty;
		public string State { get; set; } = string.Empty;
		public string City { get; set; } = string.Empty;
		public string Street { get; set; } = string.Empty;
		public string PostalCode { get; set; } = string.Empty;

		public int PassengerId { get; set; }
	}
}
