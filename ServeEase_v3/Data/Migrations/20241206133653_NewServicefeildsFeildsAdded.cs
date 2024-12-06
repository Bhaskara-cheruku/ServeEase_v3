using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServeEase_v3.Data.Migrations
{
    /// <inheritdoc />
    public partial class NewServicefeildsFeildsAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "EstimatedDurationInHours",
                table: "Services",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ExperienceDetails",
                table: "Services",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ServiceRadius",
                table: "Services",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ServiceId",
                table: "Brands",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Brands_ServiceId",
                table: "Brands",
                column: "ServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Brands_Services_ServiceId",
                table: "Brands",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Brands_Services_ServiceId",
                table: "Brands");

            migrationBuilder.DropIndex(
                name: "IX_Brands_ServiceId",
                table: "Brands");

            migrationBuilder.DropColumn(
                name: "EstimatedDurationInHours",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ExperienceDetails",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ServiceRadius",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                table: "Brands");
        }
    }
}
