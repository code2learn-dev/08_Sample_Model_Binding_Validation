namespace _8_Sample_Model_Binding_Validation.Models
{
	public class Trip
	{
		public int Id { get; set; }
		public string Country { get; set; } = string.Empty;
		public string State { get; set; } = string.Empty;
		public string City { get; set; } = string.Empty;

		public ICollection<Ticket>? Tickets { get; set; }
	}
}
