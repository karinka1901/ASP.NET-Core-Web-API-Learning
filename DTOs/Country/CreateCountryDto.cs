using System.ComponentModel.DataAnnotations;

namespace HotelListing.Api.DTOs.Country;

public class CreateCountryDto
{
    [Required]
    public required string Name { get; set; }
    [Required]
    [MaxLength(3)]
    public required string ShortName { get; set; }
}
