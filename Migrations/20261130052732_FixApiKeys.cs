using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelListing.Api.Migrations;

/// <inheritdoc />
public partial class _20261130052732_FixApiKeys : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "00413d95-e11f-4e9f-b5c1-077516d27301");

        migrationBuilder.UpdateData(
            table: "ApiKeys",
            keyColumn: "Id",
            keyValue: 1,
            column: "ExpireAtUtc",
            value: new DateTimeOffset(new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

        migrationBuilder.InsertData(
            table: "AspNetRoles",
            columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
            values: new object[] { "00413d95-e11f-4e9f-b5c1-077516d27319", "f5902261-5924-4abe-ab0d-a80b92e72d51", "Hotel Admin", "HOTEL ADMIN" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "00413d95-e11f-4e9f-b5c1-077516d27319");

        migrationBuilder.UpdateData(
            table: "ApiKeys",
            keyColumn: "Id",
            keyValue: 1,
            column: "ExpireAtUtc",
            value: new DateTimeOffset(new DateTime(2026, 11, 24, 10, 33, 57, 491, DateTimeKind.Unspecified).AddTicks(6986), new TimeSpan(0, 0, 0, 0, 0)));

        migrationBuilder.InsertData(
            table: "AspNetRoles",
            columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
            values: new object[] { "00413d95-e11f-4e9f-b5c1-077516d27301", "f5902261-5924-4abe-ab0d-a80b92e72d54", "Hotel Admin", "HOTEL ADMIN" });
    }
}
