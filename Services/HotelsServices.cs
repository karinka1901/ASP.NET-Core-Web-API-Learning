using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Hotel;
using Microsoft.EntityFrameworkCore;
using HotelListing.Api.Results;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using HotelListing.Api.Constants;
using HotelListing.Api.Contracts;

namespace HotelListing.Api.Services;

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

        var dto = await context.Hotels
            .Where(h => h.Id == hotel.Id)
            .ProjectTo<GetHotelDto>(mapper.ConfigurationProvider)
            .FirstAsync();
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
    public async Task<Result<IEnumerable<GetHotelsDto>>> GetHotelsAsync()
    {
        var hotels = await context.Hotels
            .ProjectTo<GetHotelsDto>(mapper.ConfigurationProvider)
            .ToListAsync();
        return Result<IEnumerable<GetHotelsDto>>.Success(hotels);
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

        context.Hotels.Update(hotel);
        await context.SaveChangesAsync();

        return Result.Success();


    }

}
