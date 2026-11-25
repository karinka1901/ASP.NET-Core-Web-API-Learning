using HotelListing.Api.DTOs.Booking;
using HotelListing.Api.Results;

namespace HotelListing.Api.Contracts
{
    public interface IBookingService
    {
        Task<Result<GetBookingDto>> CreateBookingAsync(CreateBookingDto dto);
        Task<Result<GetBookingDto>> UpdateBookingAsync(int hotelId, int bookingId, UpdateBookingDto updateBookingDto);
        Task<Result<IEnumerable<GetBookingDto>>> GetAdminBookingsForHotelAsync(int hotelId);
        Task<Result<IEnumerable<GetBookingDto>>> GetBookingsForHotelAsync(int hotelId);
        Task<Result> CancelBookingAsync(int hotelId, int bookingId);
        Task<Result> AdminCancelBookingAsync(int hotelId, int bookingId);
        Task<Result> AdminConfirmBookingAsync(int hotelId, int bookingId);
    }
}