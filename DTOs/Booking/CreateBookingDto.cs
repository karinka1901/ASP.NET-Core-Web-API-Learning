using HotelListing.Api.Constants;
using HotelListing.Api.Results;
using Humanizer;
using System.ComponentModel.DataAnnotations;

namespace HotelListing.Api.DTOs.Booking;

public record CreateBookingDto(
    [Required] int HotelId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    [Required][Range(minimum: 1, maximum: 10)] int Guests
    ) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
       if (CheckOut <= CheckIn)
        {
            yield return new ValidationResult("Check out must be after Check In", [nameof(CheckOut), nameof(CheckIn)]);
        }
    }
}