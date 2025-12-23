using _8_Sample_Model_Binding_Validation.Extensions;
using System.ComponentModel.DataAnnotations;

namespace _8_Sample_Model_Binding_Validation.ViewModels.Ticket
{
	public class FlightDateValidatorAttribute : ValidationAttribute
	{
		public string Name { get; set; } = string.Empty;

		public FlightDateValidatorAttribute(string name) => Name = name;

		protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
		{
			if (value is null) return new ValidationResult($"تاریخ {Name} را مشخص کنید");

			if(string.IsNullOrEmpty(value.ToString())) return new ValidationResult($"تاریخ {Name} را مشخص کنید");

			try
			{
				DateTime dateTime = value.ToString().ToGregorianDate();
				if (dateTime < DateTime.Now)
					return new ValidationResult($"تاریخ {Name} باید بزرگتر یا برابر با تاریخ جاری باشد");

				return ValidationResult.Success;
			}
			catch
			{
				return new ValidationResult($"برای تاریخ {Name} تاریخ معتبری وارد کنید");
			}
		}
	}
}
