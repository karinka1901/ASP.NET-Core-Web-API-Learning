using HotelListing.Api.Application.DTOs.Hotel;
using HotelListing.Api.Common.Models.Filtering;
using HotelListing.Api.Common.Models.Paging;
using HotelListing.Api.Common.Results;

namespace HotelListing.Api.Application.Contracts
{
    public interface IHotelsServices
    {
        Task<Result<GetHotelDto>> CreateHotelAsync(CreateHotelDto createDto);
        Task<Result> DeleteHotelAsync(int id);
        Task<Result<GetHotelDto?>> GetHotelAsync(int id);
        Task<Result<PagedResult<GetHotelsDto>>> GetHotelsAsync(PaginationParameteres paginationParameteres, HotelFilterParameters filters);
        Task<bool> HotelExistsAsync(int id);
        Task<bool> HotelExistsAsync(string name);
        Task<Result> UpdateHotelAsync(int id, UpdateHotelDto updateDto);
    }
}