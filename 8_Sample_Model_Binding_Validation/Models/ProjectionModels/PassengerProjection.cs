namespace _8_Sample_Model_Binding_Validation.Models.ProjectionModels
{
	public class PassengerProjection
	{
		public int Id { get; set; }
		public string FirstName { get; set; } = string.Empty;
		public string LastName { get; set; } = string.Empty;
		public string NationalCode { get; set; } = string.Empty; 

	}
}
