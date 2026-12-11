namespace HotelListing.Api.Domain;

public class HotelAdmin
{ 
    public int Id { get; set; }

    public Hotel? Hotel { get; set; } //navigation property
    public int HotelId { get; set; }//foreign key

    public ApplicationUser? User { get; set; }
    public required string UserId { get; set; }

}
