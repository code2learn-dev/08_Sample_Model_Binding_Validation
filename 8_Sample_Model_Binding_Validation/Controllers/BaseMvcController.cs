using _8_Sample_Model_Binding_Validation.Common;
using _8_Sample_Model_Binding_Validation.Extensions;
using _8_Sample_Model_Binding_Validation.Models;
using _8_Sample_Model_Binding_Validation.ViewModels;
using _8_Sample_Model_Binding_Validation.ViewModels.TagHelpers;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Globalization;
using System.Net;

namespace _8_Sample_Model_Binding_Validation.Controllers
{
	public abstract class BaseMvcController<
		TEntity,
		TEntityViewModel,
		TCreateEntityViewModel,
		TUpdateEntityViewModel,
		TDeleteEntityViewModel,
		TController>

		: Controller

		where TEntity : class
		where TEntityViewModel : BaseViewModel
		where TCreateEntityViewModel : BaseViewModel
		where TUpdateEntityViewModel : BaseViewModel
		where TDeleteEntityViewModel : BaseViewModel
		where TController : Controller
	{
		protected readonly TravelAgencyDbContext _dbContext;
		protected readonly DbSet<TEntity> _dbSet;

		private readonly ILogger<TController> _logger; 
		protected readonly IMapper _mapper;
		protected readonly IModelMessage<TController> _modelMessage;
		public IReadOnlyList<LinkViewModel> LinksList { get; set; }
		protected const string IndexAction = "Index";
		protected const string NotFoundAction= "NotFound";
		protected const string ErrorController = "Error";
		protected const string HomeController = "Home";

		private Dictionary<string, string> _linkCaptions;
		private string? _craetelinkAction = null;

		public Dictionary<string, string> LinkCaptions
		{
			get => _linkCaptions;

			set => _linkCaptions = value;
		}

		public string? CreateLinkAction
		{
			get => _craetelinkAction;
			set => _craetelinkAction = value;
		}

		/// <summary>
		/// constructor
		/// </summary>
		/// <param name="modelMessage">Set Messages for every class controller</param>
		/// <param name="dbContext">Main DbContext file refere to the TravelAgencyDbContext file</param>
		/// <param name="logger">Ilogger</param>
		/// <param name="validator">Inject Fluent IValidator interface</param>
		/// <param name="mapper">Inject Automapper</param>
		public BaseMvcController(
			IModelMessage<TController> modelMessage,
			TravelAgencyDbContext dbContext,
			ILogger<TController> logger, 
			IMapper mapper)
		{
			_dbContext = dbContext;
			_logger = logger;
			_dbSet = _dbContext.Set<TEntity>(); 
			_mapper = mapper;
			_modelMessage = modelMessage;
		}


		public virtual async Task<IActionResult> Index()
		{
			IReadOnlyList<TEntity> entities = await _dbSet.AsNoTracking().ToListAsync();
			var entityViewModelList = _mapper.Map<IReadOnlyList<TEntityViewModel>>(entities); 
			return View(entityViewModelList);
		}

		[HttpGet]
		public virtual IActionResult Create()
		{
			SetLinksListByActionType(ActionType.create);

			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public virtual async Task<IActionResult> Create(TCreateEntityViewModel model)
		{
			if (!ModelState.IsValid)
			{
				ModelState.MapModelErrors();
				return View(model);
			}
			TEntity entity = _mapper.Map<TEntity>(model);
			await _dbSet.AddAsync(entity);

			int createResult = await CommitChangesAsync();
			_modelMessage.SetMessage(
				ActionType.create,
				createResult > 0
				? HttpStatusCode.Created
				: HttpStatusCode.InternalServerError);

			return createResult > 0 ? RedirectToAction(nameof(Index)) : View(model);
		}

		[HttpGet]
		public virtual async Task<IActionResult> Edit(int? id)
		{
			SetLinksListByActionType(ActionType.edit);
			TEntity? entity = await FindEntityAsync(id);
			if (entity is not null)
			{
				var updateEntity = _mapper.Map<TUpdateEntityViewModel>(entity);
				return View(updateEntity);
			}

			_modelMessage.SetMessage(ActionType.update, HttpStatusCode.NotFound);
			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		public virtual async Task<IActionResult> Edit(TCreateEntityViewModel model)
		{ 
			if (!ModelState.IsValid)
			{
				ModelState.MapModelErrors();
				return View(model);
			}

			TEntity? existingEntity = await FindEntityAsync(model.Id);
			if (existingEntity is null)
			{
				_modelMessage.SetMessage(ActionType.edit, HttpStatusCode.NotFound);
				return RedirectToAction(nameof(Index));
			}
			_dbContext.Entry(existingEntity).CurrentValues.SetValues(model);
			int createResult = await CommitChangesAsync();

			_modelMessage.SetMessage(
				ActionType.edit,
				createResult > 0
				? HttpStatusCode.OK
				: HttpStatusCode.InternalServerError);

			return createResult > 0 ? RedirectToAction(nameof(Index)) : View(model);
		}

		[HttpGet]
		public virtual async Task<IActionResult> Delete(int? id)
		{
			SetLinksListByActionType(ActionType.delete);
			TEntity? entity = await FindEntityAsync(id);
			return entity is not null ? View(entity) : RedirectToAction(nameof(Index));
		}
		
		[HttpPost]
		[ValidateAntiForgeryToken]
		public virtual async Task<IActionResult> Delete(TDeleteEntityViewModel model)
		{
			TEntity? entity = await FindEntityAsync(model.Id);
			SetLinksListByActionType(ActionType.delete);
			if (entity is null)
			{
				_modelMessage.SetMessage(ActionType.delete, HttpStatusCode.NotFound);
				return RedirectToAction(nameof(Index));
			}

			_dbSet.Remove(entity);
			int deleteResult = await CommitChangesAsync();

			_modelMessage.SetMessage(
				ActionType.delete,
				deleteResult > 0
				? HttpStatusCode.OK
				: HttpStatusCode.InternalServerError);

			return deleteResult > 0
				? RedirectToAction(nameof(Index))
				: View(model);
		}

		public async Task<TEntity?> FindEntityAsync(int? id)
		{
			if (id is null or <= 0)
			{
				_logger.LogWarning("Invalid ID provided for entity of type {EntityType}: {EntityId}", typeof(TEntity).Name, id);
				return default;
			}

			TEntity? entity = await _dbSet.FindAsync(id);
			if (entity == null)
			{
				_logger.LogWarning("Entity of type {EntityType} with ID {EntityId} not found.", typeof(TEntity).Name, id);
				return default;
			}
			return entity;
		}

		protected async Task<int> CommitChangesAsync()
		{
			try
			{
				return await _dbContext.SaveChangesAsync();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return 0;
			}
		}

		public override void OnActionExecuting(ActionExecutingContext context)
		{
			string? name = ControllerContext.RouteData.Values["action"]?.ToString() ?? "index";

			ActionType action = Enum.TryParse(name.ToLower(CultureInfo.InvariantCulture), out ActionType result) ? result : ActionType.read;
			SetLinksListByActionType(action);
		}

		private void SetLinksListByActionType(ActionType actionType = ActionType.read)
		{
			string buttonCaption = actionType switch
			{
				ActionType.create => "ذخیره",
				ActionType.edit or ActionType.update => "ویرایش",
				ActionType.delete or ActionType.remove => "حذف", 
				_ => "ذخیره"
			};


			LinkViewModel indexLink =
				new LinkViewModel()
				{
					Caption = $"لیست {_linkCaptions[ActionType.read.ToString()]}",
					Action = IndexAction,
					Color = MessageType.warning.ToString(),
					Role = ActionRole.link
				};

			LinkViewModel createLink =
				new LinkViewModel()
				{
					Caption = $"ایجاد {_linkCaptions[ActionType.create.ToString()]} جدید",
					Action = !string.IsNullOrEmpty(CreateLinkAction)
							? CreateLinkAction.ToPascalCase()
							: ActionType.create.ToString().ToPascalCase(),
					Color = MessageType.success.ToString(),
					Role = ActionRole.link
				};

			LinkViewModel crudLink =
				new LinkViewModel()
				{
					Caption = buttonCaption,
					Color = actionType is not 
								ActionType.delete or ActionType.remove
							? MessageType.success.ToString()
							: MessageType.danger.ToString(),
					Role = ActionRole.button
				};

			LinksList = actionType switch
			{
				ActionType.read => [createLink],

				ActionType.details => [indexLink],

				ActionType.create or
				ActionType.add or
				ActionType.edit or
				ActionType.update or
				ActionType.delete or 
				ActionType.remove => [crudLink, indexLink],

				_ => [indexLink]
			};
			 
			TempData["Links"] = JsonConvert.SerializeObject(LinksList);
		}
	}
}
