using _8_Sample_Model_Binding_Validation.Controllers;
using _8_Sample_Model_Binding_Validation.ViewModels.Ticket;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// add DbContext with SQL Server provider service
builder.Services.AddDbContext<TravelAgencyDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// add mvc controllers with views service
builder.Services.AddControllersWithViews(options =>
{
	options.ModelBinderProviders.Insert(0, new FlightDateBinderProvider());
});

// add memory cache service
builder.Services.AddMemoryCache();

// add HSTS (HTTP Strict Transport Security) service
builder.Services.AddHsts(options =>
{
	options.Preload = true;
	options.IncludeSubDomains = true;
	options.MaxAge = TimeSpan.FromDays(60);
});

// add automapper service
builder.Services.AddAutoMapper(a => a.AddProfile<MappingProfile>());

// add fluent validation service	
//builder.Services.AddFluentValidationAutoValidation();
//builder.Services.AddFluentValidationClientsideAdapters();
//builder.Services.Scan(s =>
//	s.FromAssemblyOf<PassengerValidator>()
//	.AddClasses(c => c.AssignableTo<IValidator>())
//	.AsImplementedInterfaces()
//	.WithScopedLifetime());


// add model message service
builder.Services.AddScoped<IModelMessage<PassengersController>, PassengerModelMessage>();
builder.Services.AddScoped<IModelMessage<AddressController>, AddressModelMessage>();
builder.Services.AddScoped<IModelMessage<TripController>, TripModelMessage>();
builder.Services.AddScoped<IModelMessage<TicketController>, TicketModelMessage>();

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
	app.UseDeveloperExceptionPage();
}
else
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseStaticFiles();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
