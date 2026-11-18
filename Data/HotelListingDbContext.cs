using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace HotelListing.Api.Data
{
    public class HotelListingDbContext : IdentityDbContext<ApplicationUser> 
    {
        public HotelListingDbContext(DbContextOptions<HotelListingDbContext> options) : base (options)
        {
            
        }

        public DbSet<Country> Countries { get; set; } // table for countries
        public DbSet<Hotel> Hotels { get; set; } // table for hotels
    }
}
