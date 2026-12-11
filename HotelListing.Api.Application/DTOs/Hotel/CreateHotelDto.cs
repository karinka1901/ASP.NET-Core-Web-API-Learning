// DTOs are used to transfer data between the client and the server.
// They are used to define the shape of the data that is sent and received by the API.
// They are also used to validate the data that is sent by the client.

using System.ComponentModel.DataAnnotations;

namespace HotelListing.Api.Application.DTOs.Hotel;

public class CreateHotelDto
{
    [Required]
    public required string Name { get; set; }
    public required string Address { get; set; }

    [Range(1, 5)]
    public double Rating { get; set; }

    [Required]
    public int CountryId { get; set; }
}
