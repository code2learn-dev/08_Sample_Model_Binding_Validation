using _8_Sample_Model_Binding_Validation.Extensions;
using _8_Sample_Model_Binding_Validation.ViewModels.Trips;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace _8_Sample_Model_Binding_Validation.Controllers
{
	public class TripController : BaseMvcController<
		Trip,
		TripViewModel,
		CrudTripViewModel,
		CrudTripViewModel,
		DeleteTripViewModel,
		TripController>
	{
		Dictionary<string, string> _linkCaptions = new Dictionary<string, string>()
		{
			{ ActionType.read.ToString(), "سفرها" },
			{ ActionType.create.ToString(),  "سفر"}
		};

		public TripController(
			IModelMessage<TripController> modelMessage, 
			TravelAgencyDbContext dbContext, 
			ILogger<TripController> logger, 
			IMapper mapper) 
			: base(modelMessage, dbContext, logger, mapper)
		{
			LinkCaptions = _linkCaptions;
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public override async Task<IActionResult> Create(CrudTripViewModel model)
		{
			CrudTripViewModel crudTripModel = new CrudTripViewModel();
			await TryUpdateModelAsync<CrudTripViewModel>(crudTripModel);

			if(!ModelState.IsValid)
			{
				ModelState.MapModelErrors();
				return View(crudTripModel);
			}

			Trip trip = _mapper.Map<Trip>(crudTripModel);
			await _dbSet.AddAsync(trip);
			int addedRows = await CommitChangesAsync();
			if(addedRows > 0)
			{
				_modelMessage.SetMessage(ActionType.create, HttpStatusCode.OK);
				return RedirectToAction(nameof(Index));
			}

			_modelMessage.SetMessage(ActionType.create, HttpStatusCode.BadRequest);
			return View(crudTripModel);
		}

	}
}
