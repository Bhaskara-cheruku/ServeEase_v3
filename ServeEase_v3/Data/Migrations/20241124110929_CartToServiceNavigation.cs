using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServeEase_v3.Data.Migrations
{
    /// <inheritdoc />
    public partial class CartToServiceNavigation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Carts_ServiceId",
                table: "Carts",
                column: "ServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Services_ServiceId",
                table: "Carts",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carts_Services_ServiceId",
                table: "Carts");

            migrationBuilder.DropIndex(
                name: "IX_Carts_ServiceId",
                table: "Carts");
        }
    }
}
