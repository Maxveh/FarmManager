using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmManager.Migrations
{
    /// <inheritdoc />
    public partial class bookings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BookedEventId",
                table: "TrainerAvailabilities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainerAvailabilities_BookedEventId",
                table: "TrainerAvailabilities",
                column: "BookedEventId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainerAvailabilities_Events_BookedEventId",
                table: "TrainerAvailabilities",
                column: "BookedEventId",
                principalTable: "Events",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainerAvailabilities_Events_BookedEventId",
                table: "TrainerAvailabilities");

            migrationBuilder.DropIndex(
                name: "IX_TrainerAvailabilities_BookedEventId",
                table: "TrainerAvailabilities");

            migrationBuilder.DropColumn(
                name: "BookedEventId",
                table: "TrainerAvailabilities");
        }
    }
}
