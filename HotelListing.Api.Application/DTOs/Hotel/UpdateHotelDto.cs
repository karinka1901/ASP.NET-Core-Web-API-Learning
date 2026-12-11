using System.ComponentModel.DataAnnotations;
namespace HotelListing.Api.Application.DTOs.Hotel;

public class UpdateHotelDto : CreateHotelDto // we can reuse the CreateHotelDto for the UpdateHotelDto because they have the same properties, but we need to add the Id property to the UpdateHotelDto because we need to know which hotel we are updating.
{
    [Required]
    public int Id { get; set; }
}
