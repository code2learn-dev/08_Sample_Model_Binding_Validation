using _8_Sample_Model_Binding_Validation.Extensions;
using _8_Sample_Model_Binding_Validation.ViewModels.Ticket;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;

namespace _8_Sample_Model_Binding_Validation.Controllers
{
	public class TicketController : BaseMvcController<
		Ticket,
		TicketViewModel,
		CrudTicketViewModel,
		CrudTicketViewModel,
		DeleteTicketViewModel,
		TicketController>
	{
		private readonly DbSet<Passenger> _passengers;
		private readonly DbSet<Trip> _trips;
		private readonly IMemoryCache _memoryCache;
		private const string _basePassengerImageUrl = "https://localhost:7032/images/passengers";

		Dictionary<string, string> _linkCaptions = new Dictionary<string, string>()
		{
			{ ActionType.read.ToString(), "بلیت ها" },
			{ ActionType.create.ToString(), "بلیت" }
		};

		public TicketController(
			IModelMessage<TicketController> modelMessage,
			TravelAgencyDbContext dbContext,
			ILogger<TicketController> logger,
			IMapper mapper,
			IMemoryCache memoryCache)
			: base(modelMessage, dbContext, logger, mapper)
		{
			_passengers = _dbContext.Set<Passenger>();
			_trips = _dbContext.Set<Trip>();

			LinkCaptions = _linkCaptions;
			_memoryCache = memoryCache;
		}

		public override async Task<IActionResult> Index()
		{
			var ticketViewModelList = await (from t in _dbSet
											 join p in _passengers on t.PassengerId equals p.Id
											 select new TicketViewModel()
											 {
												 Id = t.Id,
												 Price = t.Price,
												 FlightDate = t.FlightDate.ToPersinaDate(),
												 PassengerName = $"{p.FirstName} {p.LastName}",
												 PassengerNationaCode = p.NationalCode
											 }).ToListAsync();

			return View(ticketViewModelList);
		}

		public async Task<IActionResult> ChoisePassenger()
		{
			IReadOnlyList<Passenger> passengers = await _passengers.ToListAsync();
			IReadOnlyList<PassengerViewModel> passengerViewModelList = _mapper.Map<IReadOnlyList<PassengerViewModel>>(passengers);

			return View(passengerViewModelList);
		}

		public async Task<IActionResult> ChoiseTrip(int? id)
		{
			if (id is null or <= 0) return RedirectToAction(nameof(Index));

			Passenger? passenger = await _passengers.SingleOrDefaultAsync(a => a.Id == id);
			if (passenger is null)
			{
				MessageExtensions.SetMessage("مسافری برای تهیه بلیت یافت نشد", MessageType.danger);
				return RedirectToAction(nameof(Index));
			}

			CrudPassengerTicketViewModel passengerTicketViewModel = new()
			{
				Passenger = _mapper.Map<PassengerViewModel>(passenger)
			};

			string seriliazedTicket = JsonConvert.SerializeObject(passengerTicketViewModel);
			_memoryCache.Set<string>("ticket", seriliazedTicket);

			IReadOnlyList<Trip> trips = await _trips.ToListAsync();
			var tripViewModelList = _mapper.Map<IReadOnlyList<TripViewModel>>(trips);
			return View(tripViewModelList);
		}

		[HttpGet]
		public async Task<IActionResult> ReserveTicket(int? id)
			=> await GetPassengerTicketViewModelByTripIdAsync(id);

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> ReserveTicket(CrudPassengerTicketViewModel model)
		{
			string? seriliazedData = _memoryCache.Get<string>("ticket");
			if (string.IsNullOrEmpty(seriliazedData))
				return RedirectToAction(NotFoundAction, ErrorController);

			var passengerTicketViewModel = JsonConvert.DeserializeObject<CrudPassengerTicketViewModel>(seriliazedData);
			if (passengerTicketViewModel is null)
				return RedirectToAction(NotFoundAction, ErrorController);

			if (!ModelState.IsValid)
			{
				ModelState.MapModelErrors();
				return await GetPassengerTicketViewModelByTripIdAsync(model.TripViewModel.Id);
			}

			Ticket ticket = _mapper.Map<Ticket>(model);
			await _dbSet.AddAsync(ticket);
			int addedRows = await CommitChangesAsync();

			if (addedRows > 0)
			{
				_modelMessage.SetMessage(ActionType.create, HttpStatusCode.OK);
				return RedirectToAction(nameof(Index));
			}

			_modelMessage.SetMessage(ActionType.create, HttpStatusCode.BadRequest);
			return await GetPassengerTicketViewModelByTripIdAsync(model.TripViewModel.Id);
		}

		[HttpGet]
		public override async Task<IActionResult> Edit(int? id)
		{
			if (id is null or <= 0)
			{
				_modelMessage.SetMessage(ActionType.update, HttpStatusCode.BadRequest);
				return RedirectToAction(nameof(Index));
			}

			Ticket? ticket = await _dbSet.SingleOrDefaultAsync(a => a.Id == id);
			if (ticket is null)
			{
				_modelMessage.SetMessage(ActionType.update, HttpStatusCode.NotFound);
				return RedirectToAction(nameof(Index));
			}

			var crudPassengerTicket = await (from t in _dbSet
											 join p in _passengers on t.PassengerId equals p.Id
											 join r in _trips on t.TripId equals r.Id
											 where t.Id == id
											 select new CrudPassengerTicketViewModel()
											 {
												 Passenger = new PassengerViewModel()
												 {
													 Id = p.Id,
													 FirstName = p.FirstName,
													 LastName = p.LastName,
													 NationalCode = p.NationalCode,
													 FatherFirstName = p.FatherFirstName,
													 Image = p.Image
												 },
												 TripViewModel = new TripViewModel()
												 {
													 Id = r.Id,
													 Country = r.Country,
													 State = r.State,
													 City = r.City
												 },
												 TicketViewModel = new CrudTicketViewModel()
												 {
													 Id = t.Id,
													 FlightDate = t.FlightDate.ToPersinaDate(),
													 ReturnDate = t.ReturnDate.ToPersinaDate(),
													 Price = t.Price,
													 PassengerId = p.Id,
													 TripId = r.Id
												 }
											 }).SingleOrDefaultAsync();

			if (crudPassengerTicket is null)
			{
				_modelMessage.SetMessage(ActionType.update, HttpStatusCode.NotFound);
				return RedirectToAction(nameof(Index));
			}

			if (!string.IsNullOrEmpty(crudPassengerTicket.Passenger.Image))
				TempData["Image"] = $"{_basePassengerImageUrl}/{crudPassengerTicket.Passenger.Image}";

			return View(crudPassengerTicket);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public override async Task<IActionResult> Edit(
			[Bind(Prefix = "TicketViewModel")] CrudTicketViewModel model)
		{
			if (!ModelState.IsValid)
			{
				ModelState.MapModelErrors();
				return await GetPassengerTicketViewModelByTripIdAsync(model.Id);
			}

			Ticket? ticket = await _dbSet.SingleOrDefaultAsync(a => a.Id == model.Id);
			if (ticket == null)
			{
				_modelMessage.SetMessage(ActionType.update, HttpStatusCode.NotFound);
				return RedirectToAction(nameof(Index));
			}

			ticket.FlightDate = model.FlightDate.ToGregorianDate();
			ticket.ReturnDate = model.ReturnDate.ToGregorianDate();
			ticket.Price = model.Price;

			int editedRows = await CommitChangesAsync();
			if (editedRows > 0)
			{
				_modelMessage.SetMessage(ActionType.update, HttpStatusCode.OK);
				return RedirectToAction(nameof(Index));
			}

			return await GetPassengerTicketViewModelByTripIdAsync(model.TripId);
		}

		public async Task<IActionResult> Details(int? id)
			=> await GetDeletePassengerTicketViewModelByTicketIdAsync(id);

		[HttpGet]
		public override async Task<IActionResult> Delete(int? id)
			=> await GetDeletePassengerTicketViewModelByTicketIdAsync(id);

		[HttpPost]
		[ValidateAntiForgeryToken]
		public override async Task<IActionResult> Delete([Bind(Prefix = "TicketViewModel")] DeleteTicketViewModel model)
		{
			if (model is null || model.Id <= 0)
			{
				_modelMessage.SetMessage(ActionType.delete, HttpStatusCode.BadRequest);
				return await GetDeletePassengerTicketViewModelByTicketIdAsync(model.TripId);
			}

			Ticket ticket = _mapper.Map<Ticket>(model);
			_dbSet.Remove(ticket);
			int deletedRows = await CommitChangesAsync();
			if (deletedRows > 0)
			{
				_modelMessage.SetMessage(ActionType.delete, HttpStatusCode.OK);
				return RedirectToAction(nameof(Index));
			}

			_modelMessage.SetMessage(ActionType.delete, HttpStatusCode.BadRequest);
			return await GetDeletePassengerTicketViewModelByTicketIdAsync(model.TripId);
		}

		private async Task<IActionResult> GetDeletePassengerTicketViewModelByTicketIdAsync(int? id)
		{
			if (id is null or <= 0)
			{
				_modelMessage.SetMessage(ActionType.read, HttpStatusCode.NotFound);
				return RedirectToAction(nameof(Index));
			}

			Ticket? ticket = await _dbSet.SingleOrDefaultAsync(a => a.Id == id);
			if (ticket is null)
			{
				_modelMessage.SetMessage(ActionType.read, HttpStatusCode.NotFound);
				return RedirectToAction(nameof(Index));
			}

			var passengerTicket = await (from t in _dbSet
										 join p in _passengers on t.PassengerId equals p.Id
										 join r in _trips on t.TripId equals r.Id
										 where t.Id == id
										 select new DeletePassengerTicketViewModel()
										 {
											 Passenger = new PassengerViewModel()
											 {
												 Id = p.Id,
												 FirstName = p.FirstName,
												 LastName = p.LastName,
												 NationalCode = p.NationalCode,
												 FatherFirstName = p.FatherFirstName,
												 Image = p.Image
											 },
											 TripViewModel = new TripViewModel()
											 {
												 Id = r.Id,
												 Country = r.Country,
												 State = r.State,
												 City = r.City
											 },
											 TicketViewModel = new DeleteTicketViewModel()
											 {
												 Id = t.Id,
												 Price = t.Price,
												 FlightDate = t.FlightDate.ToPersinaDate(),
												 ReturnDate = t.ReturnDate.ToPersinaDate(),
												 PassengerId = t.PassengerId,
												 TripId = t.TripId
											 }
										 }).SingleOrDefaultAsync();

			if (passengerTicket is null)
			{
				_modelMessage.SetMessage(ActionType.read, HttpStatusCode.NotFound);
				return RedirectToAction(nameof(Index));
			}

			if (!string.IsNullOrEmpty(passengerTicket.Passenger.Image))
				TempData["Image"] = $"{_basePassengerImageUrl}/{passengerTicket.Passenger.Image}";

			return View(passengerTicket);
		}

		private async Task<IActionResult> GetPassengerTicketViewModelByTripIdAsync(int? id)
		{
			string? data = _memoryCache.Get<string>("ticket");
			if (string.IsNullOrEmpty(data)) return RedirectToAction(NotFoundAction, ErrorController);
			var passengerTicketViewModel = JsonConvert.DeserializeObject<CrudPassengerTicketViewModel>(data);

			if (passengerTicketViewModel is null)
				return RedirectToAction(NotFoundAction, ErrorController);

			if (id is null or <= 0)
			{
				_modelMessage.SetMessage(ActionType.create, HttpStatusCode.BadRequest);
				return RedirectToAction(nameof(ChoiseTrip), new { id = passengerTicketViewModel.Passenger.Id });
			}

			Trip? trip = await _trips.SingleOrDefaultAsync(a => a.Id == id);
			if (trip is null)
			{
				_modelMessage.SetMessage(ActionType.create, HttpStatusCode.NotFound);
				return RedirectToAction(nameof(ChoiseTrip), new { id = passengerTicketViewModel.Passenger.Id });
			}


			passengerTicketViewModel.TripViewModel = _mapper.Map<TripViewModel>(trip);
			string serializedData = JsonConvert.SerializeObject(passengerTicketViewModel);
			_memoryCache.Set("ticket", serializedData);

			if (!string.IsNullOrEmpty(passengerTicketViewModel.Passenger.Image))
				TempData["Image"] = $"{_basePassengerImageUrl}/{passengerTicketViewModel.Passenger.Image}";

			return View(passengerTicketViewModel);
		}
	}
}
