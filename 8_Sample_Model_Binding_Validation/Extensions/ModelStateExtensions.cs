using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace _8_Sample_Model_Binding_Validation.Extensions
{
	public static class ModelStateExtensions
	{
		public static void MapModelErrors(this ModelStateDictionary? modelState)
		{
			if (modelState is null || modelState.IsValid) return;

			IReadOnlyList<string> errorMessage = modelState.Values.SelectMany(a => a.Errors).Select(e => e.ErrorMessage).ToList();

			errorMessage.MapToMessagesList(MessageType.danger);
		}
	}
}
