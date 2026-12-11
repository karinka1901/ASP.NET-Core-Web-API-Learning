using AutoMapper;
using AutoMapper.QueryableExtensions;
using HotelListing.Api.Application.Contracts;
using HotelListing.Api.Application.DTOs.Country;
using HotelListing.Api.Application.DTOs.Hotel;
using HotelListing.Api.Common.Constants;
using HotelListing.Api.Common.Models.Extensions;
using HotelListing.Api.Common.Models.Filtering;
using HotelListing.Api.Common.Models.Paging;
using HotelListing.Api.Common.Results;
using HotelListing.Api.Domain;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace HotelListing.Api.Application.Services;

public class CountriesService(HotelListingDbContext dbContext, IMapper mapper, IMemoryCache cache) : ICountriesService
{
    private const string CountryListCacheName = "countries_list_"; //can be turned into a separate class
    public async Task<Result<PagedResult<GetCountriesDto>>> GetCountriesAsync(PaginationParameteres paginationParameteres, CountryFilterParameters filters)
    {
        var searchTerm = filters?.Search?.Trim().ToLowerInvariant() ?? string.Empty;
        var cacheKey = $"{CountryListCacheName}{searchTerm}_{paginationParameteres.PageNumber}_{paginationParameteres.PageSize}";

        if (!cache.TryGetValue(cacheKey, out PagedResult<GetCountriesDto>? countries))
        {
            Console.WriteLine("Cache not found...");
            var query = dbContext.Countries.AsQueryable();
            if (!string.IsNullOrWhiteSpace(filters?.Search))
            {
                var term = filters.Search.Trim();
                query = query.Where(c => EF.Functions.Like(c.Name, $"%{term}%") || EF.Functions.Like(c.ShortName, $"%{term}"));
            }

            countries = await query
                .AsNoTracking()
                .ProjectTo<GetCountriesDto>(mapper.ConfigurationProvider)
                .ToPageResultAsync(paginationParameteres);

            if(countries is not null)
            {
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(5))
                    .SetAbsoluteExpiration(TimeSpan.FromHours(1));

                cache.Set(cacheKey, countries, cacheOptions);
            }
        }
        else
        {
            Console.WriteLine("loaded from cache");
        }
        countries ??= new PagedResult<GetCountriesDto>();

        return Result<PagedResult<GetCountriesDto>>.Success(countries);
    }

    public async Task<Result<GetCountryHotelsDto>> GetCountryHotelsAsync(int countryId, PaginationParameteres paginationParameteres, CountryFilterParameters filters)
    {
        var exists = await CountryExistsByIdAsync(countryId);
        if (!exists)
        {
            return Result<GetCountryHotelsDto>.Failure
                (new Error(ErrorCodes.NotFound, $"Country '{countryId}' was not dound"));
        }

        var countryName = await dbContext.Countries
            .Where(q => q.CountryId == countryId)
            .Select(q => q.Name)
            .SingleAsync();

        var hotelsQuery = dbContext.Hotels
            .Where(h => h.CountryId == countryId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var term = filters.Search.Trim();
            hotelsQuery = hotelsQuery.Where(h =>
    EF.Functions.Like(h.Name, $"{term}%"));
        }

        hotelsQuery = filters.SortBy?.ToLower() switch
        {
            "name" => filters.SortDescending ? hotelsQuery.OrderByDescending(h => h.Name) : hotelsQuery.OrderBy(h => h.Name),
            "rating" => filters.SortDescending ? hotelsQuery.OrderByDescending(h => h.Rating) : hotelsQuery.OrderBy(h => h.Rating),
            "price" => filters.SortDescending ? hotelsQuery.OrderByDescending(h => h.PerNightRate) : hotelsQuery.OrderBy(h => h.PerNightRate),
            _ => hotelsQuery.OrderBy(h => h.Name)
        };

        var pagedHotels = await hotelsQuery
            .AsNoTracking()
            .ProjectTo<GetHotelSlimDto>(mapper.ConfigurationProvider)
            .ToPageResultAsync(paginationParameteres);

        var result = new GetCountryHotelsDto
        {
            Id = countryId,
            Name = countryName,
            Hotels = pagedHotels

        };
        return Result<GetCountryHotelsDto>.Success(result);
    }

    public async Task<Result<GetCountryDto>> GetCountryAsync(int id)
    {
        //check the cache
        var cacheKey = $"country_{id}";
        if(!cache.TryGetValue(cacheKey, out GetCountryDto? country))
        {
            //if not found in the cache
            country = await dbContext.Countries
               .AsNoTracking()
               .Where(c => c.CountryId == id)
               .ProjectTo<GetCountryDto>(mapper.ConfigurationProvider)
               .FirstOrDefaultAsync();

            if(country is not null)
            {
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(5))
                    .SetAbsoluteExpiration(TimeSpan.FromHours(1));

                cache.Set(cacheKey, country, cacheOptions);
            }
        }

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

            var country = mapper.Map<Country>(createDto);
            dbContext.Countries.Add(country);
            await dbContext.SaveChangesAsync();

            var dto = mapper.Map<GetCountryDto>(country);

            cache.Remove($"{CountryListCacheName}"); //same as in get countries

            return Result<GetCountryDto>.Success(dto);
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

            var country = await dbContext.Countries.FindAsync(id);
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
            dbContext.Countries.Update(country);
            await dbContext.SaveChangesAsync();
            InvalidateCountryCache(id);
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
            var country = await dbContext.Countries.FindAsync(id);
            if (country is null)
            {
                return Result.NotFound(new Error("Not Found", $"Country with id {id} not found."));
            }

            dbContext.Countries.Remove(country);
            
            await dbContext.SaveChangesAsync();
            InvalidateCountryCache(id);
            return Result.Success();
        }
        catch (Exception)
        {
            return Result.Failure();
        }
    }

    public async Task<bool> CountryExistsAsync(string name)
    {
        return await dbContext.Countries
            .AnyAsync(c => c.Name.ToLower().Trim() == name.ToLower().Trim());
    }
    public async Task<bool> CountryExistsByIdAsync(int id)
    {
        return await dbContext.Countries
            .AnyAsync(c => c.CountryId == id);
    }

    private void InvalidateCountryCache(int id)
    {
        cache.Remove($"country_{id}");
    }

    #region PATCH
    public async Task<Result> PatchCountryAsync(int countryId, JsonPatchDocument<UpdateCountryDto> patchDoc)
    {
        var country = await dbContext.Countries.FindAsync(countryId);
        if (country is null)
        {
            return Result.NotFound(new Error(ErrorCodes.NotFound, $"Country '{countryId}' was not found"));
        }

        var countryDto = mapper.Map<UpdateCountryDto>(country);

        patchDoc.ApplyTo(countryDto);

        if(countryDto.Id != countryId)
        {
            return Result.BadRequest(new Error(ErrorCodes.Validation, $"Cannot modify the Id field"));
        }

        var normalisedName = countryDto.Name.ToLower().Trim();
        var duplicateExists = await dbContext.Countries
            .AnyAsync(c => c.Name.ToLower().Trim() == normalisedName && c.CountryId != countryId);

        if (duplicateExists)
        {
            return Result.Failure(new Error(ErrorCodes.Conflict, $"Country with name '{countryDto.Name}' already exists"));
        }

        mapper.Map(countryDto, country);
        dbContext.Entry(country).State = EntityState.Modified; //allows tracking
        await dbContext.SaveChangesAsync();

        return Result.Success();
    }


    #endregion
}