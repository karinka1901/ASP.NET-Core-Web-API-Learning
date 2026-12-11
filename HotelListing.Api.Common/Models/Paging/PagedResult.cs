namespace HotelListing.Api.Common.Models.Paging;

public class PagedResult<T> //can hold data of different types PagedResult<Hotel>, PagedResult<Booking> etc
{
    public IEnumerable<T> Data { get; set; } //
    public PaginationMetadata Metadata { get; set; } = new();
}
