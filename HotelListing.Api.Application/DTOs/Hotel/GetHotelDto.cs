namespace HotelListing.Api.Application.DTOs.Hotel;

public record GetHotelDto(
    int Id,
    string Name,
    string Address,
    double Rating,
    string Country
);

public record GetHotelsDto(
    int Id,
    string Name,
    string Address,
    double Rating,
    int CountryId
);

public record GetHotelSlimDto(
    string Name,
    string Address,
    double Rating
);