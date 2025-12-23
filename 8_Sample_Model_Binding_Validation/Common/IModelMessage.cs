using _8_Sample_Model_Binding_Validation.Extensions;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace _8_Sample_Model_Binding_Validation.Common
{
	public interface IModelMessage<TController> where TController : Controller
	{
		string Message { get; }

		void SetMessage(ActionType actionType, HttpStatusCode statusCode);
	}

	public enum ActionType
	{
		create,
		add,
		read,
		edit,
		update,
		delete,
		remove,
		details
	}
}
