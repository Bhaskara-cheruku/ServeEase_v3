using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServeEase_v3.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReviewsUpdatedname : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_reviews_AspNetUsers_userId",
                table: "reviews");

            migrationBuilder.DropIndex(
                name: "IX_reviews_userId",
                table: "reviews");

            migrationBuilder.DropColumn(
                name: "userId",
                table: "reviews");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "reviews",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserName",
                table: "reviews");

            migrationBuilder.AddColumn<string>(
                name: "userId",
                table: "reviews",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_reviews_userId",
                table: "reviews",
                column: "userId");

            migrationBuilder.AddForeignKey(
                name: "FK_reviews_AspNetUsers_userId",
                table: "reviews",
                column: "userId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
