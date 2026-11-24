using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelListing.Api.Migrations;

/// <inheritdoc />
public partial class _20261124103358_AddedBookingsTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "PerNightRate",
            table: "Hotels",
            type: "decimal(18,2)",
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.CreateTable(
            name: "Bookings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                HotelId = table.Column<int>(type: "int", nullable: false),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                CheckIn = table.Column<DateOnly>(type: "date", nullable: false),
                CheckOut = table.Column<DateOnly>(type: "date", nullable: false),
                Guests = table.Column<int>(type: "int", nullable: false),
                TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Bookings", x => x.Id);
                table.ForeignKey(
                    name: "FK_Bookings_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Bookings_Hotels_HotelId",
                    column: x => x.HotelId,
                    principalTable: "Hotels",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "HotelAdmins",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                HotelId = table.Column<int>(type: "int", nullable: false),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HotelAdmins", x => x.Id);
                table.ForeignKey(
                    name: "FK_HotelAdmins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_HotelAdmins_Hotels_HotelId",
                    column: x => x.HotelId,
                    principalTable: "Hotels",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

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

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_CheckIn_CheckOut",
            table: "Bookings",
            columns: new[] { "CheckIn", "CheckOut" });

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_HotelId",
            table: "Bookings",
            column: "HotelId");

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_UserId",
            table: "Bookings",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_HotelAdmins_HotelId",
            table: "HotelAdmins",
            column: "HotelId");

        migrationBuilder.CreateIndex(
            name: "IX_HotelAdmins_UserId",
            table: "HotelAdmins",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Bookings");

        migrationBuilder.DropTable(
            name: "HotelAdmins");

        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "00413d95-e11f-4e9f-b5c1-077516d27301");

        migrationBuilder.DropColumn(
            name: "PerNightRate",
            table: "Hotels");

        migrationBuilder.UpdateData(
            table: "ApiKeys",
            keyColumn: "Id",
            keyValue: 1,
            column: "ExpireAtUtc",
            value: new DateTimeOffset(new DateTime(2026, 11, 24, 9, 56, 30, 840, DateTimeKind.Unspecified).AddTicks(2359), new TimeSpan(0, 0, 0, 0, 0)));
    }
}
