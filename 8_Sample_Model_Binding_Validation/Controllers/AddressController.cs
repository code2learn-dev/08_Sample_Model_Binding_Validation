using _8_Sample_Model_Binding_Validation.Extensions;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Threading.Tasks;

namespace _8_Sample_Model_Binding_Validation.Controllers
{

	public class AddressController : BaseMvcController<
		Address,
		AddressItemViewModel,
		CrudPassengerAddressViewModel,
		CrudAddressViewModel,
		DeleteAddressViewModel,
		AddressController>
	{

		private readonly DbSet<Passenger> _passengerDbSet;
		private readonly IWebHostEnvironment _webHost;
		private string _basePasssengerUri;
		private const string PassengersDir = "passengers";

		private Dictionary<string, string> _linkCaptions = new()
		{
			{ ActionType.create.ToString(), "آدرس" },
			{ ActionType.read.ToString(), "آدرس ها" },
		};

		public AddressController(
			IModelMessage<AddressController> modelMessage,
			TravelAgencyDbContext dbContext,
			ILogger<AddressController> logger,
			IMapper mapper,
			IWebHostEnvironment webHost)
			: base(modelMessage, dbContext, logger, mapper)
		{
			LinkCaptions = _linkCaptions;
			_passengerDbSet = _dbContext.Set<Passenger>();
			_webHost = webHost;

			_basePasssengerUri = $"https://localhost:7032/images/{PassengersDir}";
		}

		public async Task<IActionResult> Add(int? id)
		{
			if (id is null or <= 0)
			{
				MessageExtensions.SetMessage("مسافری یافت نشد", MessageType.danger);
				return RedirectToAction(IndexAction, "Passengers");
			}

			Passenger? passenger = await _passengerDbSet.SingleOrDefaultAsync(a => a.Id == id);
			if (passenger is null)
			{
				MessageExtensions.SetMessage("مسافری یافت نشد", MessageType.danger);
				return RedirectToAction(IndexAction, "Passengers");
			}

			if (!string.IsNullOrEmpty(passenger.Image))
				TempData["image"] = $"{_basePasssengerUri}/{passenger.Image}";

			var addressViewModel = _mapper.Map<CrudPassengerAddressViewModel>(passenger);
			addressViewModel.Address = new CrudAddressViewModel()
			{
				PassengerId = passenger.Id
			};
			return View(addressViewModel);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Add([Bind(Prefix = "Address")] CrudAddressViewModel model)
		{
			if (!ModelState.IsValid)
			{
				ModelState.MapModelErrors();
				return RedirectToAction(nameof(Add), new { id = model.PassengerId });
			}

			Passenger? passenger = await _passengerDbSet.Include(a => a.Addresses).SingleOrDefaultAsync(c => c.Id == model.PassengerId);
			if (passenger is null)
			{
				MessageExtensions.SetMessage("مسافری یافت نشد", MessageType.danger);
				return RedirectToAction(NotFoundAction, ErrorController);
			}

			var address = _mapper.Map<Address>(model);
			passenger.Addresses ??= new List<Address>();
			passenger.Addresses.Add(address);
			_passengerDbSet.Update(passenger);
			int updateResult = await CommitChangesAsync();

			if (updateResult > 0)
			{
				_modelMessage.SetMessage(ActionType.create, HttpStatusCode.OK);
				return RedirectToAction("AddressList", "Passengers", new { passenger.Id });
			}

			_modelMessage.SetMessage(ActionType.create, HttpStatusCode.BadRequest);
			return RedirectToAction(nameof(Add), new { id = model.PassengerId });
		}

		public async Task<IActionResult> Update(int? id, int? passengerid)
		{
			CrudPassengerAddressViewModel? crudPassengerAddress = await GetPassengerWithAddressAsync(id, passengerid);
			return crudPassengerAddress != null
				? View(crudPassengerAddress)
				: RedirectToAction(IndexAction, ErrorController);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Update([Bind(Prefix = "Address")] CrudAddressViewModel model)
		{
			CrudPassengerAddressViewModel? crudPassengerAddress = await GetPassengerWithAddressAsync(model.Id, model.PassengerId);

			if (crudPassengerAddress is null) return RedirectToAction(NotFoundAction, ErrorController);

			if (!ModelState.IsValid)
			{
				ModelState.MapModelErrors();
				crudPassengerAddress.Address = model;
				return View(crudPassengerAddress);
			}

			// getting address
			Address? address = await (from p in _passengerDbSet
									  join a in _dbSet on p.Id equals a.PassengerId
									  where p.Id == model.PassengerId && a.Id == model.Id
									  select a).SingleOrDefaultAsync();
			if (address is null)
			{
				_modelMessage.SetMessage(ActionType.edit, HttpStatusCode.NotFound);
				crudPassengerAddress.Address = model;
				return View(crudPassengerAddress);
			}

			address.Country = model.Country;
			address.State = model.State;
			address.City = model.City;
			address.Street = model.Street;
			address.PostalCode = model.PostalCode;

			int updateResult = await CommitChangesAsync();
			if (updateResult > 0)
			{
				_modelMessage.SetMessage(ActionType.edit, HttpStatusCode.OK);
				return RedirectToAction("AddressList", "Passengers", new { id = model.PassengerId });
			}

			_modelMessage.SetMessage(ActionType.edit, HttpStatusCode.BadRequest);
			crudPassengerAddress.Address = model;
			return View(crudPassengerAddress);
		}

		[HttpGet]
		public async Task<ActionResult> Remove(int? id, int? passengerId)
		{
			DeletePassengerAddressViewModel? deletePassengerAddressViewModel = await GetDeletePassengerAddressViewModel(id, passengerId);

			return deletePassengerAddressViewModel is not null
				? View(deletePassengerAddressViewModel)
				: RedirectToAction(NotFoundAction, ErrorController);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Remove([Bind(Prefix = "Address")] Address model)
		{
			Address? address = await (from p in _passengerDbSet
									  join a in _dbSet on p.Id equals a.PassengerId
									  where p.Id == model.PassengerId && a.Id == model.Id
									  select a).SingleOrDefaultAsync();

			if (address is null)
			{
				_modelMessage.SetMessage(ActionType.delete, HttpStatusCode.NotFound);
				return RedirectToAction(NotFoundAction, ErrorController);
			}

			_dbSet.Remove(address);
			int deletedRows = await CommitChangesAsync();

			if (deletedRows > 0)
			{
				_modelMessage.SetMessage(ActionType.delete, HttpStatusCode.OK);
				return RedirectToAction("AddressList", "Passengers", new {id = address.PassengerId });
			}

			_modelMessage.SetMessage(ActionType.delete, HttpStatusCode.BadRequest);
			CrudPassengerAddressViewModel? crudPassengerAddressViewModel = await GetPassengerWithAddressAsync(model.Id, model.PassengerId);

			return View(crudPassengerAddressViewModel);
		}


		private async Task<CrudPassengerAddressViewModel?> GetPassengerWithAddressAsync(
			int? id, int? passengerId, bool forDelete = false)
		{
			if (id is null or <= 0 || passengerId is null or <= 0)
			{
				_modelMessage.SetMessage(ActionType.edit, HttpStatusCode.BadRequest);
				return null;
			} 

			var crudPassengerViewModel = await (from p in _passengerDbSet
												join a in _dbSet on p.Id equals a.PassengerId
												where p.Id == passengerId && a.Id == id
												select new CrudPassengerAddressViewModel()
												{
													Id = p.Id,
													FirstName = p.FirstName,
													LastName = p.LastName,
													NationalCode = p.NationalCode,
													FatherName = p.FatherFirstName,
													Image = p.Image,
													Address = new CrudAddressViewModel()
													{
														Id = a.Id,
														PassengerId = a.PassengerId,
														Country = a.Country,
														State = a.State,
														City = a.City,
														Street = a.Street,
														PostalCode = a.PostalCode
													}
												}).SingleOrDefaultAsync();


			if (crudPassengerViewModel is null) return default;

			if (!string.IsNullOrEmpty(crudPassengerViewModel.Image))
				TempData["Image"] = $"{_basePasssengerUri}/{crudPassengerViewModel.Image}";

			return crudPassengerViewModel;
		}

		private async Task<DeletePassengerAddressViewModel?> GetDeletePassengerAddressViewModel(
			int? id, int? passengerId)
		{
			if (id is null or <= 0 || passengerId is null or <= 0)
				return default;

			var deletePassengerAddressViewModel = await (from p in _passengerDbSet
														 join a in _dbSet on p.Id equals a.PassengerId
														 where p.Id == passengerId && a.Id == id
														 select new DeletePassengerAddressViewModel()
														 {
															 FirstName = p.FirstName,
															 LastName = p.LastName,
															 NationalCode = p.NationalCode,
															 FatherName = p.FatherFirstName,
															 Image = p.Image,
															 Address = new DeleteAddressViewModel()
															 {
																 Id = a.Id,
																 PassengerId = a.PassengerId,
																 Country = a.Country,
																 State = a.State,
																 City = a.City,
																 Street = a.Street,
																 PostalCode = a.PostalCode
															 }
														 }).SingleOrDefaultAsync();

			if(deletePassengerAddressViewModel is null)
				return default;

			if (!string.IsNullOrEmpty(deletePassengerAddressViewModel.Image))
				TempData["Image"] = $"{_basePasssengerUri}/{deletePassengerAddressViewModel.Image}";

			return deletePassengerAddressViewModel;
		}
	}
}
