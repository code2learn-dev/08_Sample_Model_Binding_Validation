namespace _8_Sample_Model_Binding_Validation.ViewModels.Ticket
{
	public class TicketViewModel : BaseViewModel
	{ 
		public double Price { get; set; }
		public string FlightDate { get; set; } = string.Empty;
		public string PassengerName { get; set; } = string.Empty; 
		public string PassengerNationaCode { get; set; } = string.Empty;  
	}
}
