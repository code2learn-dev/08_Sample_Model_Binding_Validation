using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace _8_Sample_Model_Binding_Validation.Controllers
{
	public class SampleController : Controller
	{
		public IActionResult Index(int? id)
		{
			int modelId = id ?? 0;
			if (Request.Query.ContainsKey("id"))
				modelId = int.TryParse(Request.Query["id"].ToString(), 
						  out int result) ? result : 0;

			return View(modelId);
		} 


		/// <summary>
		/// Getting Header Accept in the method parameters list by
		/// model binding and using with [FromHeader]
		/// 
		/// set the Accept-header in client-side e.x: in javascipt code or
		/// if the main app in web api set it by client application
		/// </summary>
		/// <param name="accept"></param>
		/// <returns></returns>
		[HttpGet]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Accept([FromHeader(Name = "Accept")] string accept)
		//public async Task<IActionResult> Accept([FromHeader(Name = "accept-encoding")] string encoding)
		{
			string acceptFormat = "xml";

			if (accept.Contains(MediaTypeNames.Application.Json))
				acceptFormat = "json";

			return View(acceptFormat);
		}

		public IActionResult DataFrom()
		{
			return View();
		}

	}
}
