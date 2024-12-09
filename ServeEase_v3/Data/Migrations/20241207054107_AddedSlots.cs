using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServeEase_v3.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedSlots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Slot_Availabilities_AvailabilityId",
                table: "Slot");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Slot",
                table: "Slot");

            migrationBuilder.RenameTable(
                name: "Slot",
                newName: "ServiceSlots");

            migrationBuilder.RenameColumn(
                name: "SlotId",
                table: "ServiceSlots",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Slot_AvailabilityId",
                table: "ServiceSlots",
                newName: "IX_ServiceSlots_AvailabilityId");

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "StartTime",
                table: "ServiceSlots",
                type: "time",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "EndTime",
                table: "ServiceSlots",
                type: "time",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ServiceSlots",
                table: "ServiceSlots",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceSlots_Availabilities_AvailabilityId",
                table: "ServiceSlots",
                column: "AvailabilityId",
                principalTable: "Availabilities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceSlots_Availabilities_AvailabilityId",
                table: "ServiceSlots");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ServiceSlots",
                table: "ServiceSlots");

            migrationBuilder.RenameTable(
                name: "ServiceSlots",
                newName: "Slot");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Slot",
                newName: "SlotId");

            migrationBuilder.RenameIndex(
                name: "IX_ServiceSlots_AvailabilityId",
                table: "Slot",
                newName: "IX_Slot_AvailabilityId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartTime",
                table: "Slot",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(TimeSpan),
                oldType: "time");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndTime",
                table: "Slot",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(TimeSpan),
                oldType: "time");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Slot",
                table: "Slot",
                column: "SlotId");

            migrationBuilder.AddForeignKey(
                name: "FK_Slot_Availabilities_AvailabilityId",
                table: "Slot",
                column: "AvailabilityId",
                principalTable: "Availabilities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
