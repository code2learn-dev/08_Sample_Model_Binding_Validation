using Microsoft.AspNetCore.Mvc;

namespace _8_Sample_Model_Binding_Validation.Controllers
{
	public class ErrorController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
		public IActionResult NotFound()
		{
			return View();
		}

	}
}
