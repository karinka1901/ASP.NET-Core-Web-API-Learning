using AutoMapper;
using AutoMapper.QueryableExtensions;
using HotelListing.Api.Constants;
using HotelListing.Api.Contracts;
using HotelListing.Api.Data;
using HotelListing.Api.Data.Enums;
using HotelListing.Api.DTOs.Booking;
using HotelListing.Api.Results;
using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;

namespace HotelListing.Api.Services;

public class BookingService(HotelListingDbContext context, IUsersService usersService, IMapper mapper) : IBookingService
{
    public async Task<Result<IEnumerable<GetBookingDto>>> GetAdminBookingsForHotelAsync(int hotelId)
    {
        var userId = usersService.UserId;

        var isHotelAdminUser = await context.HotelAdmins
            .AnyAsync(q => q.UserId == userId && q.HotelId == hotelId);

        if (!isHotelAdminUser)
            return Result<IEnumerable<GetBookingDto>>.Failure(new Error(ErrorCodes.Forbid, $"You are not the admin"));

        var hotelExists = await context.Hotels.AnyAsync(h => h.Id == hotelId);
        if (!hotelExists)
            return Result<IEnumerable<GetBookingDto>>.NotFound();

        var bookings = await context.Bookings
            .Where(b => b.HotelId == hotelId)
            .OrderBy(b => b.CheckIn)
            .ProjectTo<GetBookingDto>(mapper.ConfigurationProvider)
            .ToListAsync();

        return Result<IEnumerable<GetBookingDto>>.Success(bookings);
    }

    public async Task<Result<IEnumerable<GetBookingDto>>> GetBookingsForHotelAsync(int hotelId)
    {
        var userId = usersService.UserId;

        var hotelExists = await context.Hotels.AnyAsync(h => h.Id == hotelId);
        if (!hotelExists)
            return Result<IEnumerable<GetBookingDto>>.NotFound();

        var bookings = await context.Bookings
            .Where(b => b.HotelId == hotelId && b.UserId == userId)
            .OrderBy(b => b.CheckIn)
            .ProjectTo<GetBookingDto>(mapper.ConfigurationProvider)
            .ToListAsync();

        return Result<IEnumerable<GetBookingDto>>.Success(bookings);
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
        var booking = mapper.Map<Booking>(dto);
        booking.UserId = userId;    
        context.Bookings.Add(booking);
        await context.SaveChangesAsync();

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
}

