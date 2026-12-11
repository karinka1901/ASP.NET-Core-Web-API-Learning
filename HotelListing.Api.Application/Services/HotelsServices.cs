using HotelListing.Api.Domain;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using HotelListing.Api.Common.Constants;
using HotelListing.Api.Common.Results;
using HotelListing.Api.Application.DTOs.Hotel;
using HotelListing.Api.Application.Contracts;
using HotelListing.Api.Common.Models.Paging;
using HotelListing.Api.Common.Models.Extensions;
using HotelListing.Api.Common.Models.Filtering;

namespace HotelListing.Api.Application.Services;

public class HotelsServices(HotelListingDbContext context, ICountriesService countriesService, IMapper mapper) : IHotelsServices
{

    public async Task<bool> HotelExistsAsync(int id)
    {
        return await context.Hotels.AnyAsync(e => e.Id == id);
    }
    public async Task<bool> HotelExistsAsync(string name)
    {
        return await context.Hotels.AnyAsync(c => c.Name.ToLower().Trim() == name.ToLower().Trim());
    }

    public async Task<Result<GetHotelDto>> CreateHotelAsync(CreateHotelDto createDto)
    {
        var countryExists = await countriesService.CountryExistsByIdAsync(createDto.CountryId);
        if (!countryExists)
        {
            return Result<GetHotelDto>.Failure(new Error(ErrorCodes.NotFound, $"Country '{createDto.CountryId}' not found"));
        }

        var duplicate = await HotelExistsAsync(createDto.CountryId);
        if (duplicate)
        {
            return Result<GetHotelDto>.Failure(new Error(ErrorCodes.Conflict, $"Hotel '{createDto.CountryId}' already exist"));
        }

        var hotel = mapper.Map<Hotel>(createDto);
        context.Hotels.Add(hotel);
        await context.SaveChangesAsync();

        var dto = mapper.Map<GetHotelDto>(hotel);
        return Result<GetHotelDto>.Success(dto);
    }
    public async Task<Result> DeleteHotelAsync(int id)
    {
        var hotel = await context.Hotels.FindAsync(id);
        if (hotel is null)
        {
            return Result.NotFound(new Error(ErrorCodes.NotFound, $"Hotel with id '{id}' not found."));
        }
        context.Hotels.Remove(hotel);
        await context.SaveChangesAsync();

        return Result.Success();

    }


    public async Task<Result<PagedResult<GetHotelsDto>>> GetHotelsAsync(PaginationParameteres paginationParameteres, HotelFilterParameters filters)
    {
        var query = context.Hotels.AsQueryable();
        if (filters.CountryId.HasValue)
        {
            query = query.Where(q => q.CountryId == filters.CountryId);
        }
        if (filters.MinRating.HasValue)
        {
            query = query.Where(q => q.Rating >= filters.MinRating.Value);
        }
        if (filters.MaxRating.HasValue)
        {
            query = query.Where(q => q.Rating <= filters.MaxRating.Value);
        }
        if (filters.MinPrice.HasValue)
        {
            query = query.Where(q => q.PerNightRate >= filters.MinPrice.Value);
        }
        if (filters.MaxPrice.HasValue)
        {
            query = query.Where(q => q.PerNightRate <= filters.MaxPrice.Value);
        }
        if (!string.IsNullOrWhiteSpace(filters.Location))
        {
            var location = filters.Location.Trim();
            query = query.Where(h => EF.Functions.Like(h.Address, $"%{location}%"));
        }
        //generic search param
        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var search = filters.Search.Trim();
            query = query.Where(h => EF.Functions.Like(h.Name, $"%{search}%")
                                    || EF.Functions.Like (h.Address, $"%{search}%"));
           // query = query.Where(h => h.Name.Contains(filters.Search) || h.Address.Contains(filters.Search));
        }

        query = filters.SortBy?.ToLower() switch
        {
            "name" => filters.SortDescending ? query.OrderByDescending(h => h.Name) : query.OrderBy(h => h.Name),
            "rating" => filters.SortDescending ? query.OrderByDescending(h => h.Rating) : query.OrderBy(h => h.Rating),
            "price" => filters.SortDescending ? query.OrderByDescending(h => h.PerNightRate) : query.OrderBy(h => h.PerNightRate),
            _ => query.OrderBy(h => h.Name)
        };

        var hotels = await query
            .ProjectTo<GetHotelsDto>(mapper.ConfigurationProvider)
            .ToPageResultAsync(paginationParameteres);
        return Result<PagedResult<GetHotelsDto>>.Success(hotels);
    }


    public async Task<Result<GetHotelDto?>> GetHotelAsync(int id)
    {
        var hotel = await context.Hotels
           .Where(h => h.Id == id)
           .ProjectTo<GetHotelDto>(mapper.ConfigurationProvider)
           .FirstOrDefaultAsync();

        if (hotel is null)
        {
            return Result<GetHotelDto?>.Failure(new Error(ErrorCodes.NotFound, $"Hotel '{id}' was not found"));
        }
        return Result<GetHotelDto?>.Success(hotel);
    }
    public async Task<Result> UpdateHotelAsync(int id, UpdateHotelDto updateDto)
    {
        if (id != updateDto.Id)
        {
            return Result.BadRequest(new Error(ErrorCodes.Validation, "Id route value does not match payload Id"));
        }

        var hotel = await context.Hotels.FindAsync(id);
        if (hotel is null)
        {
            return Result.NotFound(new Error(ErrorCodes.NotFound, $"Hotel '{id}' was not found"));
        }

        var countryExists = await countriesService.CountryExistsByIdAsync(updateDto.CountryId);
        if (!countryExists)
        {
            return Result.NotFound(new Error(ErrorCodes.NotFound, $"Copuntry '{updateDto.CountryId}' was not found"));
        }

        hotel.Name = updateDto.Name;
        hotel.Address = updateDto.Address;
        hotel.Rating = updateDto.Rating;
        hotel.CountryId = updateDto.CountryId;

        context.Hotels.Update(hotel); //starts tracking

        await context.SaveChangesAsync();

        return Result.Success();


    }

}
