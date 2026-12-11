using HotelListing.Api.Application.DTOs.Country;
using HotelListing.Api.Application.DTOs.Hotel;
using HotelListing.Api.Common.Models.Filtering;
using HotelListing.Api.Common.Models.Paging;
using HotelListing.Api.Common.Results;
using Microsoft.AspNetCore.JsonPatch;

namespace HotelListing.Api.Application.Contracts
{
    public interface ICountriesService
    {
        Task<bool> CountryExistsAsync(string name);
        Task<bool> CountryExistsByIdAsync(int id);
        Task<Result<GetCountryDto>> CreateCountryAsync(CreateCountryDto createDto);
        Task<Result> DeleteCountryAsync(int id);
        Task<Result<PagedResult<GetCountriesDto>>> GetCountriesAsync(PaginationParameteres paginationParameteres, CountryFilterParameters filters);
        Task<Result<GetCountryDto>> GetCountryAsync(int id);
        Task<Result<GetCountryHotelsDto>> GetCountryHotelsAsync(int countryId, PaginationParameteres paginationParameteres, CountryFilterParameters filters);
        Task<Result> UpdateCountryAsync(int id, UpdateCountryDto updateDto);
        Task<Result> PatchCountryAsync(int id, JsonPatchDocument<UpdateCountryDto> pathDoc);
    }
}