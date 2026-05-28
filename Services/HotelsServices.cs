using HotelListing.Api.Contracts;
using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Hotel;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Services
{
    public class HotelsServices(HotelListingDbContext context) : IHotelsServices
    {
        public async Task<bool> HotelExistsAsync(int id)
        {
            return await context.Hotels.AnyAsync(e => e.Id == id);
        }
        public async Task<GetHotelDto> CreateHotelAsync(CreateHotelDto createDto)
        {
            var hotel = new Hotel
            {
                Name = createDto.Name,
                Address = createDto.Address,
                Rating = createDto.Rating,
                CountryId = createDto.CountryId
            };
            context.Hotels.Add(hotel);
            await context.SaveChangesAsync();
            return new GetHotelDto(
                hotel.Id,
                hotel.Name,
                hotel.Address,
                hotel.Rating,
                string.Empty
            );
        }
        public async Task DeleteHotelAsync(int id)
        {
            var hotel = await context.Hotels.FindAsync(id) ?? throw new Exception($"Hotel with id {id} not found.");
            context.Hotels.Remove(hotel);
            await context.SaveChangesAsync();

        }
        public async Task<IEnumerable<GetHotelsDto>> GetHotelsAsync()
        {
            // SELECT * FROM Hotels LEFT JOIN Countries ON Hotels.CountryId = Countries.Id
            return await context.Hotels
                .Include(q=>q.Country)
                .Select(h => new GetHotelsDto(
                    h.Id,
                    h.Name,
                    h.Address,
                    h.Rating,
                    h.CountryId))
                .ToListAsync();
        }
        public async Task<GetHotelDto?> GetHotelAsync(int id)
        {
            var hotel = await context.Hotels
               .Where(h => h.Id == id)
               .Select(h => new GetHotelDto(
                   h.Id,
                   h.Name,
                   h.Address,
                   h.Rating,
                   h.Country!.Name))
               .FirstOrDefaultAsync();

            return hotel ?? null;
        }
        public async Task UpdateHotelAsync(int id, UpdateHotelDto updateDto)
        {
            var hotel = await context.Hotels.FindAsync(id) ?? throw new Exception($"Hotel with id {id} not found.");
            hotel.Name = updateDto.Name;
            hotel.Address = updateDto.Address;
            hotel.Rating = updateDto.Rating;
            hotel.CountryId = updateDto.CountryId;

            context.Entry(hotel).State = EntityState.Modified;
            context.Hotels.Update(hotel);

            await context.SaveChangesAsync();
        }

    }
}
