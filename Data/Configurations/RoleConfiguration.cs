using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelListing.Api.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            new IdentityRole
            {
                Id = "af6c7b82-bf3b-4e1f-b8d1-60203d76371f", //generated online
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "8b4295dc-18f3-4376-b2df-b36ef576b351"

            },
            new IdentityRole
            {
                Id = "a5162f6d-414a-4851-a1b6-de4c5011bf5b",
                Name = "User",
                NormalizedName = "USER",
                ConcurrencyStamp = "f5902261-5924-4abe-ab0d-a80b92e72d54"
            },
             new IdentityRole
             {
                 Id = "00413d95-e11f-4e9f-b5c1-077516d27319",
                 Name = "Hotel Admin",
                 NormalizedName = "HOTEL ADMIN",
                 ConcurrencyStamp = "f5902261-5924-4abe-ab0d-a80b92e72d51"
             }

            );
    }
}


