using _8_Sample_Model_Binding_Validation.Common;
using _8_Sample_Model_Binding_Validation.Controllers;
using _8_Sample_Model_Binding_Validation.Extensions;
using System.Net;

namespace _8_Sample_Model_Binding_Validation.ViewModels.Passengers
{
	public class PassengerModelMessage : IModelMessage<PassengersController>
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
						? "مسافر با موفقیت ذخیره گردید"
						: "خطا در ثبت مسافر جدید"; 
					break;

				case ActionType.edit:
					_message = statusCode == HttpStatusCode.OK
						? "اطلاعات مسافر با موفقیت ویرایش گردید"
						: statusCode is HttpStatusCode.NotFound
							? "مسافر مورد نظر یافت نشد"
							: "خطا در ویرایش مسافر"; 
					break;

				case ActionType.delete:
					_message = statusCode == HttpStatusCode.OK
						? "مسافر با موفقیت حذف گردید"
						: statusCode is HttpStatusCode.NotFound
							? "مسافر مورد نظر یافت نشد"
							: "خطا در حذف مسافر";
					break;

				case ActionType.read:
					_message = statusCode is HttpStatusCode.NotFound
						? "مسافر مورد نظر یافت نشد"
						: string.Empty;
					break;

				default:
					_message = string.Empty;
					break;
			}

			if(!string.IsNullOrEmpty(_message))
				MessageExtensions.SetMessage(_message, messageType);

		}
	}
}
