namespace _8_Sample_Model_Binding_Validation.Models
{
	public class Passenger
	{
		public int Id { get; set; }
		public string FirstName { get; set; } = string.Empty;
		public string LastName { get; set; } = string.Empty;
		public string NationalCode { get; set; } = string.Empty;
		public int Age { get; set; }
		public string Image { get; set; } = string.Empty;
		public string FatherFirstName { get; set; } = string.Empty;

		public ICollection<Address>? Addresses { get; set; }

		public ICollection<Ticket>? Tickets { get; set; }
	}
}
