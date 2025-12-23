using FluentValidation.Results;

namespace _8_Sample_Model_Binding_Validation.Extensions
{
	public static class FluentValidationExtensions
	{
		public static void ToModelErrorsList(
			this ValidationResult? validationResult)
		{
			if(validationResult is null || validationResult.IsValid) return;

			IReadOnlyList<string> modelErrors = [.. validationResult.Errors.Select(error => error.ErrorMessage)];

			modelErrors.MapToMessagesList(MessageType.danger);
		}
	}
}
