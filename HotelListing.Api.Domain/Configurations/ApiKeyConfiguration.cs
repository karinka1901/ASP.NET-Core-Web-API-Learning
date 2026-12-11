using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelListing.Api.Domain.Configurations;

public class ApiKeyConfiguration : IEntityTypeConfiguration<ApiKey>
{
    public void Configure(EntityTypeBuilder<ApiKey> builder)
    {
        builder.HasIndex(k => k.Key).IsUnique();
        builder.HasData(
            new ApiKey
            {
                Id = 1, //generated online
                AppName = "app",
                CreatedAtUtc = new DateTime(2026, 1, 1),
                ExpireAtUtc = new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero),
                Key = "dXNlcjJAbG9jYWxob3N0LmNvbTpQYXNzd29yZDEyMyEhheh"

            }

            );
    }
}


