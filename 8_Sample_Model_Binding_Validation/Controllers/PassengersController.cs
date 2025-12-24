using _8_Sample_Model_Binding_Validation.Extensions;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace _8_Sample_Model_Binding_Validation.Controllers
{
	public class PassengersController : BaseMvcController<
		Passenger,
		PassengerViewModel,
		CreatePassengerViewModel,
		UpdatePassengerViewModel,
		DeletePassengerViewModel,
		PassengersController>
	{
		private readonly IWebHostEnvironment _webHost;

		private const string PassengersDir = "passengers";

		private string _basePasssengerUri;

		private Dictionary<string, string> _linkCaptions = new()
		{
			{ ActionType.create.ToString(), "مسافر" },
			{ ActionType.read.ToString(), "مسافران" },
		};

		private string _createLinkCaption = "add";

		public PassengersController(
			IModelMessage<PassengersController> modelMessage,
			TravelAgencyDbContext dbContext,
			ILogger<PassengersController> logger,
			IMapper mapper,
			IWebHostEnvironment webHost)
			: base(modelMessage, dbContext, logger, mapper)
		{
			LinkCaptions = _linkCaptions;
			CreateLinkAction = _createLinkCaption;
			_webHost = webHost;

			_basePasssengerUri = $"https://localhost:7032/images/{PassengersDir}";
		}

		[HttpGet]
		public IActionResult Add()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Add(CreatePassengerViewModel model, IFormFile? File)
		{
			if (!ModelState.IsValid)
			{
				ModelState.MapModelErrors();
				return View(model);
			}

			if (File is not null && File.Length > 0)
			{
				string fileName = $"{model.FirstName}_{model.LastName}";
				string? imageName = await File.SaveFile(fileName, PassengersDir, _webHost);
				if (string.IsNullOrEmpty(imageName))
				{
					ModelState.AddModelError(nameof(model.Image), "خطا در ذخیره تصویر مسافر");
					return View(model);
				}

				model.Image = imageName;
			}

			Passenger passenger = _mapper.Map<Passenger>(model);
			await _dbSet.AddAsync(passenger);
			int createResult = await CommitChangesAsync();

			_modelMessage.SetMessage(ActionType.create,
									createResult > 0
									? HttpStatusCode.OK
									: HttpStatusCode.BadRequest);

			return createResult > 0 ? RedirectToAction(nameof(Index)) : View(model);
		}

		[HttpGet]
		public async Task<IActionResult> Update(int? id)
		{
			Passenger? passenger = await GetPassengerAsync(id);
			if (passenger is null) return RedirectToAction(nameof(Index));

			var crudPassengerViewModel = _mapper.Map<UpdatePassengerViewModel>(passenger);

			SetPassengerImage(crudPassengerViewModel.Image);

			return View(crudPassengerViewModel);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Update(UpdatePassengerViewModel model, IFormFile? File)
		{
			if (!ModelState.IsValid)
			{
				ModelState.MapModelErrors();
				return View(model);
			}

			if (File is not null && File.Length > 0)
			{
				string? updatedImageName = await File.EditImage(model.Image, $"{model.FirstName}_{model.LastName}", PassengersDir, _webHost);

				model.Image = !string.IsNullOrEmpty(updatedImageName)
					? updatedImageName : model.Image;
			}

			Passenger passenger = _mapper.Map<Passenger>(model);
			_dbSet.Update(passenger);
			int updatedRows = await CommitChangesAsync();

			_modelMessage.SetMessage(ActionType.edit,
				updatedRows > 0 ? HttpStatusCode.OK : HttpStatusCode.BadRequest);

			return updatedRows > 0 ? RedirectToAction(nameof(Index)) : View(model);
		}

		[HttpGet]
		public override async Task<IActionResult> Delete(int? id)
		{
			Passenger? passenger = await GetPassengerAsync(id);
			if (passenger is null) return RedirectToAction(nameof(Index));

			SetPassengerImage(passenger.Image);

			var deletePassengerViewModel = _mapper.Map<DeletePassengerViewModel>(passenger);

			return View(deletePassengerViewModel);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public override async Task<IActionResult> Delete(DeletePassengerViewModel model)
		{
			Passenger? passenger = await _dbSet.SingleOrDefaultAsync(a => a.Id == model.Id);
			if(passenger is null)
			{
				_modelMessage.SetMessage(ActionType.delete, HttpStatusCode.NotFound);
				return View(model);
			}

			passenger.Image.DeleteFile(PassengersDir, _webHost);
			
			_dbSet.Remove(passenger);
			int deleteResult = await CommitChangesAsync();
			_modelMessage.SetMessage(ActionType.delete,
				deleteResult > 0 ? HttpStatusCode.OK : HttpStatusCode.BadRequest);

			return deleteResult > 0 ? RedirectToAction(nameof(Index)) : View(model);
		}

		public async Task<bool> SearchByNationCode(string? nationalCode)
		{
			if (string.IsNullOrEmpty(nationalCode)) return true;

			if (nationalCode.Length < 10) return true;

			Passenger? passenger = await _dbSet.Where(a => a.NationalCode == nationalCode).FirstOrDefaultAsync();
			
			return passenger == null;
		}


		public async Task<IActionResult> Details(int? id)
		{
			Passenger? passenger = await GetPassengerAsync(id);
			if (passenger is null) return RedirectToAction(nameof(Index));

			SetPassengerImage(passenger.Image);

			var passengerViewModel = _mapper.Map<DeletePassengerViewModel>(passenger);
			return View(passengerViewModel);
		}
		
		public async Task<IActionResult> AddressList(int? id)
		{
			Passenger? passenger = await _dbSet.Include(a => a.Addresses).SingleOrDefaultAsync(a => a.Id == id);
			if(passenger is null)
			{
				MessageExtensions.SetMessage("مسافری یافت نشد", MessageType.danger);
				return RedirectToAction(nameof(Index));
			}

			SetPassengerImage(passenger.Image);

			var passengerAddressList = _mapper.Map<PassengerAddressListViewModel>(passenger);
			return View(passengerAddressList);
		}


		private async Task<Passenger?> GetPassengerAsync(int? id)
		{
			if (id is null or <= 0)
			{
				_modelMessage.SetMessage(ActionType.edit, HttpStatusCode.BadRequest);
				return null;
			}

			Passenger? passenger = await _dbSet.SingleOrDefaultAsync(a => a.Id == id);
			if (passenger is null)
			{
				_modelMessage.SetMessage(ActionType.edit, HttpStatusCode.BadRequest);
				return null;
			}

			return passenger;
		}

		private void SetPassengerImage(string? image)
		{
			if (!string.IsNullOrEmpty(image))
			{
				var passengerImage = $"{_basePasssengerUri}/{image}";
				TempData["Image"] = passengerImage;
			}
			else
			{
				TempData["Image"] = $"{_basePasssengerUri}/avatar.png";
			}
		}
	}
}
