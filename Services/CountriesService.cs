using HotelListing.Api.Contracts;
using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Country;
using HotelListing.Api.DTOs.Hotel;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Services;

public class CountriesService(HotelListingDbContext context) : ICountriesService
{
    public async Task<IEnumerable<GetCountriesDto>> GetCountriesAsync()
    {
        return await context.Countries
            .Select(c => new GetCountriesDto(
                c.CountryId,
                c.Name,
                c.ShortName))
            .ToListAsync();
    }

    public async Task<GetCountryDto?> GetCountryAsync(int id)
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
        return country ?? null;
    }

    public async Task<GetCountryDto> CreateCountryAsync(CreateCountryDto createDto)
    {
        var country = new Country
        {
            Name = createDto.Name,
            ShortName = createDto.ShortName
        };
        context.Countries.Add(country);
        await context.SaveChangesAsync();
        return new GetCountryDto(
            country.CountryId,
            country.Name,
            country.ShortName,
            null
        );
    }

    public async Task UpdateCountryAsync(int id, UpdateCountryDto updateDto)
    {
        var country = await context.Countries.FindAsync(id) ?? throw new Exception($"Country with id {id} not found.");
        country.Name = updateDto.Name;
        country.ShortName = updateDto.ShortName;
        await context.SaveChangesAsync();
    }

    public async Task DeleteCountryAsync(int id)
        {
            var country = await context.Countries.FindAsync(id) ?? throw new Exception($"Country with id {id} not found.");
            context.Countries.Remove(country);
            await context.SaveChangesAsync();
    }

   public async Task<bool> CountryExistsAsync(int id)
    {
        return await context.Countries.AnyAsync(e => e.CountryId == id);
    }
}
