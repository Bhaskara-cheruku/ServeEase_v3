using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServeEase_v3.Data.Migrations
{
    /// <inheritdoc />
    public partial class CartUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SlotId",
                table: "Carts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SlotId",
                table: "Carts");
        }
    }
}
