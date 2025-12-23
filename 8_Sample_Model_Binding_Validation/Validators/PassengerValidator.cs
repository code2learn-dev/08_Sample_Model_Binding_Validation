using _8_Sample_Model_Binding_Validation.ViewModels.Passengers;
using FluentValidation;

namespace _8_Sample_Model_Binding_Validation.Validators
{
	public class PassengerValidator : AbstractValidator<CreatePassengerViewModel>
	{
		public PassengerValidator()
		{
			RuleFor(p => p.FirstName) 
				.NotEmpty().WithMessage("نام مسافر را وارد کنید.") 
				.Length(2, 200).WithMessage("نام مسافر باید بین 2 تا 200 کاراکتر باشد.");

			RuleFor(p => p.LastName)
				.NotEmpty().WithMessage("نام خانوادگی مسافر را وارد کنید.")
				.Length(2, 200).WithMessage("نام خانوادگی مسافر باید بین 2 تا 200 کاراکتر باشد.");

			RuleFor(p => p.NationalCode)
				.NotEmpty().WithMessage("کد ملی مسافر را وارد کنید.")
				.Length(10).WithMessage("کد ملی مسافر باید دقیقاً 10 رقم باشد.");

			RuleFor(p => p.Age)
				.NotEmpty().WithMessage("سن مسافر را وارد کنید.")
				.GreaterThan(2).WithMessage("سن مسافر باید بیشتر از 2 سال باشد.");

			RuleFor(p => p.Image)
				.NotEmpty().WithMessage("تصویر مسافر را وارد کنید.")
				.MaximumLength(200).WithMessage("نام فایل مسافر نباید بیش از 200 حرف باشد");
		}
	}
}
