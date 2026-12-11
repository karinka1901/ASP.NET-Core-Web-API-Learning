using HotelListing.Api.Application.DTOs.Booking;
using HotelListing.Api.Common.Models.Filtering;
using HotelListing.Api.Common.Models.Paging;
using HotelListing.Api.Common.Results;

namespace HotelListing.Api.Application.Contracts
{
    public interface IBookingService
    {
        Task<Result<GetBookingDto>> CreateBookingAsync(CreateBookingDto dto);
        Task<Result<GetBookingDto>> UpdateBookingAsync(int hotelId, int bookingId, UpdateBookingDto updateBookingDto);
        Task<Result<PagedResult<GetBookingDto>>> GetAdminBookingsForHotelAsync(int hotelId, PaginationParameteres paginationParameteres, BookingFilterParameters filters);
        Task<Result<PagedResult<GetBookingDto>>> GetBookingsForHotelAsync(int hotelId, PaginationParameteres paginationParameters, BookingFilterParameters filters);
        Task<Result> CancelBookingAsync(int hotelId, int bookingId);
        Task<Result> AdminCancelBookingAsync(int hotelId, int bookingId);
        Task<Result> AdminConfirmBookingAsync(int hotelId, int bookingId);
    }
}