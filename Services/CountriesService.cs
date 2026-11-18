using HotelListing.Api.Contracts;
using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Country;
using HotelListing.Api.DTOs.Hotel;
using HotelListing.Api.Results;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Services;

public class CountriesService(HotelListingDbContext context) : ICountriesService
{
    public async Task<Result<IEnumerable<GetCountriesDto>>> GetCountriesAsync()
    {
        var countries = await context.Countries
            .Select(c => new GetCountriesDto(
                c.CountryId,
                c.Name,
                c.ShortName))
            .ToListAsync();

        return Result<IEnumerable<GetCountriesDto>>.Success(countries);
    }
    
    public async Task<Result<GetCountryDto>> GetCountryAsync(int id)
    {
        var country = await context.Countries
           .Where(c => c.CountryId == id)
           .Select(c => new GetCountryDto(
               c.CountryId,
               c.Name,
               c.ShortName,
               c.Hotels.Select(h => new GetHotelSlimDto(
                   h.Name,
                   h.Address,
                   h.Rating
               )).ToList()
               ))
           .FirstOrDefaultAsync();
        return country != null
            ? Result<GetCountryDto>.Success(country)
            : Result<GetCountryDto>.NotFound();
    }

    public async Task<Result<GetCountryDto>> CreateCountryAsync(CreateCountryDto createDto)
    {
        try
        {
            var exists = await CountryExistsAsync(createDto.Name);
            if (exists)
            {
                return Result<GetCountryDto>.Failure(new Error("Conflict", $"Country with name '{createDto.Name}' already exists"));
            }

            var country = new Country
            {
                Name = createDto.Name,
                ShortName = createDto.ShortName
            };
            context.Countries.Add(country);
            await context.SaveChangesAsync();

            return Result<GetCountryDto>.Success(new GetCountryDto(
                country.CountryId,
                country.Name,
                country.ShortName,
                null
            ));
        }

        catch (Exception)
        {
            return Result<GetCountryDto>.Failure();
        }

    }

    public async Task<Result> UpdateCountryAsync(int id, UpdateCountryDto updateDto)
    {
        try
        {
            if (id != updateDto.Id)
            {
                return Result.BadRequest(new Error("Validation", "Id route value does not match payload Id."));
            }

            var country = await context.Countries.FindAsync(id);
            if (country is null)
            {
                return Result.NotFound(new Error("Not Found", $"Country '{id}' was not found"));
            }

            //var duplicateName = await CountryExistsAsync(updateDto.Name);
            //if (duplicateName)
            //{
            //    return Result.Failure(new Error("Conflict", $"Country with name '{updateDto.Name}'already exists. "));
            //}

            country.Name = updateDto.Name;
            country.ShortName = updateDto.ShortName;
            context.Countries.Update(country);
            await context.SaveChangesAsync();

            return Result.Success();

        }
        catch (Exception)
        {
            return Result.Failure();
        }
    }

    public async Task<Result> DeleteCountryAsync(int id)
    {
        try
        {
            var country = await context.Countries.FindAsync(id);
            if (country is null)
            {
                return Result.NotFound(new Error("Not Found", $"Country with id {id} not found."));
            }

            context.Countries.Remove(country);
            await context.SaveChangesAsync();

            return Result.Success();
        }
        catch (Exception)
        {
            return Result.Failure();
        }
    }

    public async Task<bool> CountryExistsAsync(string name)
    {
        return await context.Countries
            .AnyAsync(c => c.Name.ToLower().Trim() == name.ToLower().Trim());
    }
    public async Task<bool> CountryExistsByIdAsync(int id)
    {
        return await context.Countries
            .AnyAsync(c => c.CountryId == id);
    }
}
