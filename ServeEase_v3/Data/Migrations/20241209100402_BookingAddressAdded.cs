using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServeEase_v3.Data.Migrations
{
    /// <inheritdoc />
    public partial class BookingAddressAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BookingAddressId",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_BookingAddressId",
                table: "Bookings",
                column: "BookingAddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_UserAddresses_BookingAddressId",
                table: "Bookings",
                column: "BookingAddressId",
                principalTable: "UserAddresses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_UserAddresses_BookingAddressId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_BookingAddressId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "BookingAddressId",
                table: "Bookings");
        }
    }
}
