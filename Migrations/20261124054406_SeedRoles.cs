using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelListing.Api.Migrations;

/// <inheritdoc />
public partial class _20261124054406_SeedRoles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "a5162f6d-414a-4851-a1b6-de4c5011bf5b",
            column: "ConcurrencyStamp",
            value: "f5902261-5924-4abe-ab0d-a80b92e72d54");

        migrationBuilder.UpdateData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "af6c7b82-bf3b-4e1f-b8d1-60203d76371f",
            column: "ConcurrencyStamp",
            value: "8b4295dc-18f3-4376-b2df-b36ef576b351");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "a5162f6d-414a-4851-a1b6-de4c5011bf5b",
            column: "ConcurrencyStamp",
            value: "1f607ff5-eac7-4556-9a7e-c1b86f849be4");

        migrationBuilder.UpdateData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "af6c7b82-bf3b-4e1f-b8d1-60203d76371f",
            column: "ConcurrencyStamp",
            value: "b33dd27f-790e-4406-a8f7-d9409a96cd5c");
    }
}
