using _8_Sample_Model_Binding_Validation.Extensions;
using _8_Sample_Model_Binding_Validation.ViewModels.Ticket;
using AutoMapper;

namespace _8_Sample_Model_Binding_Validation.Common
{
	public class MappingProfile : Profile 
	{
		public MappingProfile()
		{
			CreateMap<Passenger, PassengerViewModel>();
			CreateMap<CreatePassengerViewModel, Passenger>();
			CreateMap<Passenger, CreatePassengerViewModel>();
			CreateMap<Passenger, DeletePassengerViewModel>();
			CreateMap<Passenger, UpdatePassengerViewModel>();
			CreateMap<UpdatePassengerViewModel, Passenger>();

			CreateMap<Address, AddressItemViewModel>();
			CreateMap<Passenger, PassengerAddressListViewModel>()
				.ForMember(dto => dto.AddressList,
				opt => opt.MapFrom(src => src.Addresses))

				.ForMember(dto => dto.FullName,
				opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));

			CreateMap<Passenger, CrudPassengerAddressViewModel>();
			CreateMap<CrudAddressViewModel, Address>();
			CreateMap<Address, CrudAddressViewModel>();
			CreateMap<Address, DeleteAddressViewModel>();

			CreateMap<Trip, TripViewModel>(); 
			CreateMap<CrudTripViewModel, Trip>();
			CreateMap<Trip, CrudTripViewModel>();
			CreateMap<Trip, DeleteTripViewModel>();

			CreateMap<CrudPassengerTicketViewModel, Ticket>()
				.ForMember(dto => dto.PassengerId,
				opt => opt.MapFrom(src => src.Passenger.Id))
				.ForMember(dto => dto.TripId,
				opt => opt.MapFrom(src => src.TripViewModel.Id))
				.ForMember(dto => dto.FlightDate,
				opt => opt.MapFrom(src => src.TicketViewModel.FlightDate.ToGregorianDate()))
				.ForMember(dto => dto.ReturnDate,
				opt => opt.MapFrom(src => src.TicketViewModel.ReturnDate.ToGregorianDate()))
				.ForMember(dto => dto.Price,
				opt => opt.MapFrom(src => src.TicketViewModel.Price));
			CreateMap<DeleteTicketViewModel, Ticket>()
				.ForMember(dto => dto.FlightDate,
				opt => opt.MapFrom(src => src.FlightDate.ToGregorianDate()))
				.ForMember(dto => dto.ReturnDate,
				opt => opt.MapFrom(src => src.ReturnDate.ToGregorianDate()));
		}
	}
}
