using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelListing.Api.Migrations;

/// <inheritdoc />
public partial class _20261124095631_AddedDefaultApiKey : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "ApiKeys",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.InsertData(
            table: "ApiKeys",
            columns: new[] { "Id", "AppName", "CreatedAtUtc", "ExpireAtUtc", "Key" },
            values: new object[] { 1, "app", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 11, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 11, 24, 9, 56, 30, 840, DateTimeKind.Unspecified).AddTicks(2359), new TimeSpan(0, 0, 0, 0, 0)), "dXNlcjJAbG9jYWxob3N0LmNvbTpQYXNzd29yZDEyMyEhheh" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "ApiKeys",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "ApiKeys");
    }
}
