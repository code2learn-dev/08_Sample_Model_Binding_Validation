using _8_Sample_Model_Binding_Validation.Extensions;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace _8_Sample_Model_Binding_Validation.ViewModels.Ticket
{
	public class FlightDateModelBinder : IModelBinder
	{
		public Task BindModelAsync(ModelBindingContext bindingContext)
		{
			if (bindingContext is null) throw new ArgumentNullException("DateTime is null");

			string modelName = bindingContext.ModelName;
			var valueProviderResult = bindingContext.ValueProvider.GetValue(modelName);

			if (valueProviderResult == ValueProviderResult.None)
				return Task.CompletedTask;

			bindingContext.ModelState.SetModelValue(modelName, valueProviderResult);

			var valueResult = valueProviderResult.FirstValue;

			if (string.IsNullOrEmpty(valueResult)) return Task.CompletedTask;

			try
			{
				DateTime flightDate = valueResult.ToGregorianDate();
				bindingContext.Result = ModelBindingResult.Success(flightDate);
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				bindingContext.ModelState.TryAddModelError(modelName, "تاریخ نامعتبر می باشد");
			}

			return Task.CompletedTask;
		}
	}

	public class FlightDateBinderProvider : IModelBinderProvider
	{
		public IModelBinder? GetBinder(ModelBinderProviderContext context)
		{
			if (context is null) throw new ArgumentNullException(nameof(context));

			if(context.Metadata is not null &&
				context.Metadata.ModelType == typeof(DateTime) &&
				context.Metadata.ModelType == typeof(DateTime?)) 
				return new FlightDateModelBinder();

			return null;
		}
	}
}
