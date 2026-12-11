using HotelListing.Api.Common.Models.Paging;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Common.Models.Extensions;

public static class QueryableExtension
{
    public static async Task<PagedResult<T>> ToPageResultAsync<T>(
        this IQueryable<T> source, 
        PaginationParameteres paginationParam)
    {
        var totalCount = await source.CountAsync();
        var items = await source
            .Skip((paginationParam.PageNumber - 1) * paginationParam.PageSize) //skip 0 records when on page 1
            .Take(paginationParam.PageSize) //take up to 50 (set page size)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)paginationParam.PageSize);

        var metadata = new PaginationMetadata
        {
            CurrentPage = paginationParam.PageNumber,
            PageSize = paginationParam.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            HasNext = paginationParam.PageNumber < totalPages,
            HasPrevious = paginationParam.PageNumber > 1
        };

        return new PagedResult<T>
        {
            Data = items,
            Metadata = metadata
        };

    }

}
