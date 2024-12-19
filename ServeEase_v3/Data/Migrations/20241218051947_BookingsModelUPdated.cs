using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServeEase_v3.Data.Migrations
{
    /// <inheritdoc />
    public partial class BookingsModelUPdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AddressLine1Snapshot",
                table: "Bookings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AddressLine2Snapshot",
                table: "Bookings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CitySnapshot",
                table: "Bookings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LatitudeSnapshot",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LongitudeSnapshot",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PostalCodeSnapshot",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StateSnapshot",
                table: "Bookings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AddressLine1Snapshot",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "AddressLine2Snapshot",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "CitySnapshot",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "LatitudeSnapshot",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "LongitudeSnapshot",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "PostalCodeSnapshot",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "StateSnapshot",
                table: "Bookings");
        }
    }
}
