using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Data
{
    public class HotelListingDbContext : DbContext
    {
        public HotelListingDbContext(DbContextOptions<HotelListingDbContext> options) : base (options)
        {
            
        }

        public DbSet<Country> Countries { get; set; } // table for countries
        public DbSet<Hotel> Hotels { get; set; } // table for hotels
    }
}
