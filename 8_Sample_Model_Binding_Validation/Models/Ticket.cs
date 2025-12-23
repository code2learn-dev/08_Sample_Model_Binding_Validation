namespace _8_Sample_Model_Binding_Validation.Models
{
	public class Ticket
	{
		public int Id { get; set; } 
		public double Price { get; set; } 
		public DateTime FlightDate { get; set; }
		public DateTime ReturnDate { get; set; }

		public int PassengerId { get; set; }

		public int TripId { get; set; }
		public Trip? Trip { get; set; }
	}
}
