using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelListing.Api.Migrations;

/// <inheritdoc />
public partial class _20261124051651_AddedDefaultRoles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "36b4fb5f-9181-447c-9bff-20842a88f36e");

        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "f32a91a5-bbd6-43b6-a35a-b65f95b43e98");

        migrationBuilder.InsertData(
            table: "AspNetRoles",
            columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
            values: new object[,]
            {
                { "a5162f6d-414a-4851-a1b6-de4c5011bf5b", "1f607ff5-eac7-4556-9a7e-c1b86f849be4", "User", "USER" },
                { "af6c7b82-bf3b-4e1f-b8d1-60203d76371f", "b33dd27f-790e-4406-a8f7-d9409a96cd5c", "Admin", "ADMIN" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "a5162f6d-414a-4851-a1b6-de4c5011bf5b");

        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "af6c7b82-bf3b-4e1f-b8d1-60203d76371f");

        migrationBuilder.InsertData(
            table: "AspNetRoles",
            columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
            values: new object[,]
            {
                { "36b4fb5f-9181-447c-9bff-20842a88f36e", "f1c07043-54c3-4c1d-8f9b-47de2fb62610", "User", "USER" },
                { "f32a91a5-bbd6-43b6-a35a-b65f95b43e98", "dc1cf72b-be74-446c-91e4-7fac87fd7a18", "Admin", "ADMIN" }
            });
    }
}
