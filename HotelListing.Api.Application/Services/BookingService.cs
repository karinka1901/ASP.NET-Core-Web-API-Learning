using AutoMapper;
using AutoMapper.QueryableExtensions;
using HotelListing.Api.Application.Contracts;
using HotelListing.Api.Application.DTOs.Booking;
using HotelListing.Api.Common.Constants;
using HotelListing.Api.Common.Enums;
using HotelListing.Api.Common.Models.Extensions;
using HotelListing.Api.Common.Models.Filtering;
using HotelListing.Api.Common.Models.Paging;
using HotelListing.Api.Common.Results;
using HotelListing.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Application.Services;

public class BookingService(HotelListingDbContext context, IUsersService usersService, IMapper mapper) : IBookingService
{
    public async Task<Result<PagedResult<GetBookingDto>>> GetAdminBookingsForHotelAsync(int hotelId, PaginationParameteres paginationParameteres, BookingFilterParameters filters)
    {
        var userId = usersService.UserId;

        var isHotelAdminUser = await context.HotelAdmins
            .AnyAsync(q => q.UserId == userId && q.HotelId == hotelId);

        if (!isHotelAdminUser)
            return Result<PagedResult<GetBookingDto>>.Failure(new Error(ErrorCodes.Forbid, $"You are not the admin"));

        var hotelExists = await context.Hotels.AnyAsync(h => h.Id == hotelId);
        if (!hotelExists)
            return Result<PagedResult<GetBookingDto>>.NotFound();

        var query = ApplyFilters(hotelId, filters);

        var bookings = await query
            .ProjectTo<GetBookingDto>(mapper.ConfigurationProvider)
            .ToPageResultAsync(paginationParameteres);

        return Result<PagedResult<GetBookingDto>>.Success(bookings);
    }

    public async Task<Result<PagedResult<GetBookingDto>>> GetBookingsForHotelAsync(int hotelId, PaginationParameteres paginationParameters, BookingFilterParameters filters)
    {
        var userId = usersService.UserId;

        var hotelExists = await context.Hotels.AnyAsync(h => h.Id == hotelId);
        if (!hotelExists)
            return Result<PagedResult<GetBookingDto>>.NotFound();

        var query = ApplyFilters(hotelId, filters);

        var bookings = await query
            .Where(b => b.UserId == userId)
            .ProjectTo<GetBookingDto>(mapper.ConfigurationProvider)
            .ToPageResultAsync(paginationParameters);

        return Result<PagedResult<GetBookingDto>>.Success(bookings);
    }

    public async Task<Result<GetBookingDto>> CreateBookingAsync(CreateBookingDto dto)
    {
        var userId = usersService.UserId;

        //if (string.IsNullOrWhiteSpace(userId))
        //    return Result<GetBookingDto>.Failure(new Error(ErrorCodes.Validation, "User is required"));

        var hotel = await context.Hotels
            .Where(h => h.Id == dto.HotelId)
            .FirstOrDefaultAsync();
        if (hotel is null)
            return Result<GetBookingDto>.Failure(new Error(ErrorCodes.NotFound, $"Hotel '{dto.HotelId}' was not found"));

        bool overlaps = await IsOverlap(dto.HotelId, userId, dto.CheckIn, dto.CheckOut);
        if (overlaps)
            return Result<GetBookingDto>.Failure(new Error(ErrorCodes.Conflict, "The selected dates overlap with an axisting booking."));

        var nights = dto.CheckOut.DayNumber - dto.CheckIn.DayNumber;
        var totalPrice = hotel.PerNightRate * nights;

        #region old method
        //var booking = new Booking
        //{
        //    HotelId = dto.HotelId,
        //    UserId = userId,
        //    CheckIn = dto.CheckIn,
        //    CheckOut = dto.CheckOut,
        //    Guests = dto.Guests,
        //    TotalPrice = totalPrice,
        //    Status = BookingStatusEnum.Pending
        //};
        #endregion

        var booking = mapper.Map<Booking>(dto);
        booking.UserId = userId;
        context.Bookings.Add(booking);
        await context.SaveChangesAsync();

        #region old method
        //var created = new GetBookingDto(
        //    booking.Id,
        //    hotel.Id,
        //    hotel.Name,
        //    dto.CheckIn,
        //    dto.CheckOut,
        //    dto.Guests,
        //    totalPrice,
        //    BookingStatusEnum.Pending.ToString(),
        //    booking.CreatedAtUtc,
        //    booking.UpdatedAtUtc
        //    );
        #endregion

        var created = mapper.Map<GetBookingDto>(booking);

        return Result<GetBookingDto>.Success(created);
    }

    public async Task<Result<GetBookingDto>> UpdateBookingAsync(int hotelId, int bookingId, UpdateBookingDto dto)
    {
        var userId = usersService.UserId;

        //if (string.IsNullOrWhiteSpace(userId))
        //    return Result<GetBookingDto>.Failure(new Error(ErrorCodes.Validation, "User is required"));

        bool overlaps = await IsOverlap(hotelId, userId, dto.CheckIn, dto.CheckOut, bookingId);

        if (overlaps)
            return Result<GetBookingDto>.Failure(new Error(ErrorCodes.Conflict, "The selected dates overlap with an axisting booking."));

        var booking = await context.Bookings
            .Include(b => b.Hotel)
            .FirstOrDefaultAsync(b =>
                b.Id == bookingId
                && b.HotelId == hotelId
                && b.UserId == userId
            );

        if (booking is null)
            return Result<GetBookingDto>.Failure(new Error(ErrorCodes.NotFound, $"Booking '{bookingId}' was not found"));

        if (booking.Status == BookingStatusEnum.Cancelled)
            return Result<GetBookingDto>.Failure(new Error(ErrorCodes.Conflict, "Cancelled bookings cannot be modified"));

        mapper.Map(dto, booking);

        var perNight = booking.Hotel!.PerNightRate;
        booking.TotalPrice = perNight * (dto.CheckOut.DayNumber - dto.CheckIn.DayNumber);
        booking.UpdatedAtUtc = DateTime.UtcNow;

        await context.SaveChangesAsync();

        #region oldmethod
        //var updated = new GetBookingDto(
        //    booking.Id,
        //    booking.HotelId,
        //    booking.Hotel!.Name,
        //    booking.CheckIn,
        //    booking.CheckOut,
        //    booking.Guests,
        //    booking.TotalPrice,
        //    booking.Status.ToString(),
        //    booking.CreatedAtUtc,
        //    booking.UpdatedAtUtc
        //    );
        #endregion

        var updated = mapper.Map<GetBookingDto>(booking);

        return Result<GetBookingDto>.Success(updated);
    }

    public async Task<Result> CancelBookingAsync(int hotelId, int bookingId)
    {
        var userId = usersService.UserId;

        var booking = await context.Bookings
            .Include(b => b.Hotel)
            .FirstOrDefaultAsync(b =>
                b.Id == bookingId
                && b.HotelId == hotelId
                && b.UserId == userId
            );

        if (booking is null)
            return Result.Failure(new Error(ErrorCodes.NotFound, $"Booking '{bookingId}' was not found"));

        if (booking.Status == BookingStatusEnum.Cancelled)
            return Result.Failure(new Error(ErrorCodes.Conflict, "Cancelled bookings cannot be modified"));

        booking.Status = BookingStatusEnum.Cancelled;
        booking.UpdatedAtUtc = DateTime.UtcNow;
        await context.SaveChangesAsync();

        return Result.Success();

    }

    public async Task<Result> AdminCancelBookingAsync(int hotelId, int bookingId)
    {
        var userId = usersService.UserId;

        var isHotelAdminUser = await context.HotelAdmins
            .AnyAsync(q => q.UserId == userId && q.HotelId == hotelId);

        if (!isHotelAdminUser)
            return Result.Failure(new Error(ErrorCodes.Forbid, $"You are not the admin"));

        var booking = await context.Bookings
            .Include(b => b.Hotel)
            .FirstOrDefaultAsync(b =>
                b.Id == bookingId
                && b.HotelId == hotelId
                && b.UserId == userId
            );

        if (booking is null)
            return Result.Failure(new Error(ErrorCodes.NotFound, $"Booking '{bookingId}' was not found"));

        if (booking.Status == BookingStatusEnum.Cancelled)
            return Result.Failure(new Error(ErrorCodes.Conflict, "Cancelled bookings cannot be modified"));

        booking.Status = BookingStatusEnum.Cancelled;
        booking.UpdatedAtUtc = DateTime.UtcNow;
        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> AdminConfirmBookingAsync(int hotelId, int bookingId)
    {
        var userId = usersService.UserId;

        var isHotelAdminUser = await context.HotelAdmins
            .AnyAsync(q => q.UserId == userId && q.HotelId == hotelId);

        if (!isHotelAdminUser)
            return Result.Failure(new Error(ErrorCodes.Failure, $"You are not the admin"));

        var booking = await context.Bookings
            .Include(b => b.Hotel)
            .FirstOrDefaultAsync(b =>
                b.Id == bookingId
                && b.HotelId == hotelId

            );

        if (booking is null)
            return Result.Failure(new Error(ErrorCodes.NotFound, $"Booking '{bookingId}' was not found"));

        if (booking.Status == BookingStatusEnum.Cancelled)
            return Result.Failure(new Error(ErrorCodes.Conflict, "Cancelled bookings cannot be modified"));

        booking.Status = BookingStatusEnum.Confirmed;
        booking.UpdatedAtUtc = DateTime.UtcNow;
        await context.SaveChangesAsync();

        return Result.Success();

    }

    public async Task<bool> IsOverlap(int hotelId, string userId, DateOnly checkIn, DateOnly checkOut, int? bookingId = null)
    {

        var query = context.Bookings
            .Where(
                b => b.HotelId == hotelId
                && b.Status != BookingStatusEnum.Cancelled
                && checkIn < b.CheckOut
                && checkOut > b.CheckIn
                && b.UserId == userId)
            .AsQueryable(); //building a query

        if (bookingId.HasValue)
        {
            query = query.Where(q => q.Id != bookingId.Value);
        }


        return await query.AnyAsync();
    }

    private IQueryable<Booking>ApplyFilters(int hotelId, BookingFilterParameters filters)
    {
        var query = context.Bookings.Where(b => b.HotelId == hotelId);

        if (filters.Status.HasValue)
            query = query.Where(b => b.Status == filters.Status.Value);

        if (filters.CheckInFrom.HasValue)
            query = query.Where(b => b.CheckIn >= filters.CheckInFrom.Value);

        if (filters.CheckInTo.HasValue)
            query = query.Where(b => b.CheckIn <= filters.CheckInTo.Value);
        
        if (filters.CheckOutFrom.HasValue)
            query = query.Where(b => b.CheckOut >= filters.CheckOutFrom.Value);

        if (filters.CheckOutTo.HasValue)
            query = query.Where(b => b.CheckOut <= filters.CheckOutTo.Value);

        if (filters.MinPrice.HasValue)
            query = query.Where(b => b.TotalPrice >= filters.MinPrice.Value);

        if (filters.MaxPrice.HasValue)
            query = query.Where(b => b.TotalPrice <= filters.MaxPrice.Value);

        if (filters.MinGuests.HasValue)
            query = query.Where(b => b.Guests >= filters.MinGuests.Value);

        if (filters.MaxGuests.HasValue)
            query = query.Where(b => b.TotalPrice <= filters.MaxGuests.Value);

        query = filters.SortBy?.ToLower() switch
        {
            "checkin" => filters.SortDescending
                ? query.OrderByDescending(b => b.CheckIn) //order from newest to oldest
                : query.OrderBy(b => b.CheckIn) ,//order from oldest to newest
            
            "checkout" => filters.SortDescending
                ? query.OrderByDescending(b => b.CheckOut) 
                : query.OrderBy(b => b.CheckOut),

            "price" => filters.SortDescending
                ? query.OrderByDescending(b => b.TotalPrice)
                : query.OrderBy(b => b.TotalPrice),

            "created" => filters.SortDescending
                ? query.OrderByDescending(b => b.CreatedAtUtc)
                : query.OrderBy(b => b.CreatedAtUtc),
            
            _ => query
        };
        return query;
    }
    
    
}


