using HotelListing.Api.DTOs.Hotel;

namespace HotelListing.Api.Contracts
{
    public interface IHotelsServices
    {
        Task<GetHotelDto> CreateHotelAsync(CreateHotelDto createDto);
        Task DeleteHotelAsync(int id);
        Task<GetHotelDto?> GetHotelAsync(int id);
        Task<IEnumerable<GetHotelsDto>> GetHotelsAsync();
        Task<bool> HotelExistsAsync(int id);
        Task UpdateHotelAsync(int id, UpdateHotelDto updateDto);
    }
}