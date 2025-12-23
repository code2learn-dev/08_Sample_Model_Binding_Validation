using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace _8_Sample_Model_Binding_Validation.Validators
{
	//public class FileValidatorAttribute : ValidationAttribute, IClientModelValidator
	public class FileValidatorAttribute : ValidationAttribute
	{
		public int MaxSize { get; set; }

		public string[] AllowedTypes { get; set; } = [];

		public bool Mandatory { get; set; } = true;

		private readonly string _maxSizeErrorMessage;
		private readonly string _invalidExtensionErrorMessage;

		public FileValidatorAttribute(int maxSize, params string[] allowedFormats)
		{
			MaxSize = maxSize * (1024 * 1024);
			AllowedTypes = allowedFormats; 

			_maxSizeErrorMessage = "اندازه فایل انتخابی باید کمتر از 5 مگابایت بابشد";
			_invalidExtensionErrorMessage = "فرمت فایل انتخابی نامعتبر می باشد";
		}

		protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
		{
			if (Mandatory && value is null) return new ValidationResult("تصویری انتخاب نشده است");

			if(value is not null &&
				value is IFormFile file &&
				file.Length > 0)
			{
				if (file.Length > MaxSize) return new ValidationResult("حجم فایل انتخابی بیش از 5 مگابایت می باشد");

				var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
				if (!AllowedTypes.Contains(ext))
					return new ValidationResult("فرمت فایل انتخابی نامعتبر است");

				return ValidationResult.Success;
			}

			return !Mandatory 
				? ValidationResult.Success
				: new ValidationResult("تصویری انتخاب نشده است");
		}

		//public void AddValidation(ClientModelValidationContext context)
		//{
		//	if (context is null) return;

		//	MergeAttribute(context.Attributes, "data-val", "true");

		//	// file required
		//	MergeAttribute(context.Attributes, "data-val-required", "فایلی برای تصویر مسافر انتخاب نشده است");

		//	// Max file size 
		//	MergeAttribute(context.Attributes, "data-val-maxfilesize", _maxSizeErrorMessage);
		//	MergeAttribute(context.Attributes, "data-val-maxfilesize-max", MaxSize.ToString());
			 
		//	// Allowed extensions (comma-separated, preserve dots or remove them consistently)
		//	var allowedJoined = string.Join(",", AllowedTypes); // e.g. ".jpg,.png,.jpeg"
		//	MergeAttribute(context.Attributes, "data-val-fileextensions", _invalidExtensionErrorMessage);
		//	MergeAttribute(context.Attributes, "data-val-fileextensions-extens", allowedJoined);
		//}

		//private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
		//{
		//	if(!attributes.ContainsKey(key))
		//	{
		//		attributes.Add(key, value);
		//		return true;
		//	}

		//	return false;
		//}
	}
}
