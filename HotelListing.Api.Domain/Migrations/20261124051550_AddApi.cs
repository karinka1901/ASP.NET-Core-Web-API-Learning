using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelListing.Api.Migrations;

/// <inheritdoc />
public partial class _20261124051550_AddApi : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ApiKeys",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Key = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                AppName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ExpireAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ApiKeys", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "AspNetRoles",
            columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
            values: new object[,]
            {
                { "36b4fb5f-9181-447c-9bff-20842a88f36e", "f1c07043-54c3-4c1d-8f9b-47de2fb62610", "User", "USER" },
                { "f32a91a5-bbd6-43b6-a35a-b65f95b43e98", "dc1cf72b-be74-446c-91e4-7fac87fd7a18", "Admin", "ADMIN" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_ApiKeys_Key",
            table: "ApiKeys",
            column: "Key",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ApiKeys");

        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "36b4fb5f-9181-447c-9bff-20842a88f36e");

        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "f32a91a5-bbd6-43b6-a35a-b65f95b43e98");
    }
}
