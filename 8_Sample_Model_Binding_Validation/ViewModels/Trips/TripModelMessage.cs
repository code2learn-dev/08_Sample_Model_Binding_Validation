using _8_Sample_Model_Binding_Validation.Controllers;
using _8_Sample_Model_Binding_Validation.Extensions;
using System.Net;

namespace _8_Sample_Model_Binding_Validation.ViewModels.Trips
{
	public class TripModelMessage : IModelMessage<TripController>
	{
		private string _message = string.Empty;

		public string Message => _message;

		public void SetMessage(ActionType actionType, HttpStatusCode statusCode)
		{
			MessageType messageType = statusCode == HttpStatusCode.OK
				? MessageType.success
				: MessageType.danger;

			switch (actionType)
			{
				case ActionType.create:
					_message = statusCode == HttpStatusCode.OK
						? "مشخصات سفر با موفقیت ذخیره گردید"
						: "خطا در ثبت مشخصات سفر";
					break;

				case ActionType.edit:
					_message = statusCode == HttpStatusCode.OK
						? "مشخصات سفر با موفقیت ویرایش گردید"
						: statusCode is HttpStatusCode.NotFound
							? "مشخصات سفر مورد نظر یافت نشد"
							: "خطا در ویرایش مشخصات سفر";
					break;

				case ActionType.delete:
					_message = statusCode == HttpStatusCode.OK
						? "مشخصات سفر با موفقیت حذف گردید"
						: statusCode is HttpStatusCode.NotFound
							? "مشخصات سفر مورد نظر یافت نشد"
							: "خطا در حذف مشخصات سفر";
					break;

				case ActionType.read:
					_message = statusCode is HttpStatusCode.NotFound
						? "مشخصات سفر مورد نظر یافت نشد"
						: string.Empty;
					break;

				default:
					_message = string.Empty;
					break;
			}

			if (!string.IsNullOrEmpty(_message))
				MessageExtensions.SetMessage(_message, messageType);

		}
	}
}
