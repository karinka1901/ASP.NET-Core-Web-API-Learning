using AutoMapper;
using HotelListing.Api.Application.DTOs.Booking;
using HotelListing.Api.Application.DTOs.Country;
using HotelListing.Api.Application.DTOs.Hotel;
namespace HotelListing.Api.Application.MappingProfile;
using HotelListing.Api.Domain;

public class HotelMappingProfile : Profile
{
    public HotelMappingProfile()
    {
        CreateMap<CreateHotelDto, Hotel>();
        CreateMap<Hotel, GetHotelDto>()
            .ForMember(d => d.Country, cfg => cfg.MapFrom(s => s.Country!.Name));
        CreateMap<Hotel, GetHotelsDto>();
        CreateMap<Hotel, GetHotelSlimDto>();

    }
}

public class CountryMappingProfile : Profile
{
    public CountryMappingProfile()
    {
        CreateMap<Country, GetCountryDto>()
            .ForMember(d => d.Id, opt => opt.MapFrom(c => c.CountryId));

        CreateMap<Country, GetCountriesDto>().
            ForMember(d => d.Id, opt => opt.MapFrom(c => c.CountryId));
        CreateMap<CreateCountryDto, Country>();

        CreateMap<Country, UpdateCountryDto>()
            .ForMember(d => d.Id, opt => opt.MapFrom(s => s.CountryId))
            .ReverseMap()
            .ForMember(d => d.CountryId, opt => opt.MapFrom(s => s.Id));

    }
}

public sealed class BookingMappingProfile : Profile
{
    public BookingMappingProfile()
    {
        //mapping outgoing data//recieving bookings from database
        CreateMap<Booking, GetBookingDto>()
            .ForMember(d => d.HotelName, o => o.MapFrom(s => s.Hotel!.Name))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));


        CreateMap<CreateBookingDto, Booking>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.UserId, o => o.Ignore())
            .ForMember(d => d.TotalPrice, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.CreatedAtUtc, o => o.Ignore())
            .ForMember(d => d.UpdatedAtUtc, o => o.Ignore())
            .ForMember(d => d.Hotel, o => o.Ignore());

        CreateMap<UpdateBookingDto, Booking>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.UserId, o => o.Ignore())
            .ForMember(d => d.TotalPrice, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.CreatedAtUtc, o => o.Ignore())
            .ForMember(d => d.UpdatedAtUtc, o => o.Ignore())
            .ForMember(d => d.Hotel, o => o.Ignore());
    }

}