using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardGameLoungeHub.Migrations
{
    /// <inheritdoc />
    public partial class LinkBookingToSession : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GameSessionId",
                table: "SessionBookings",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SessionBookings_GameSessionId",
                table: "SessionBookings",
                column: "GameSessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_SessionBookings_GameSessions_GameSessionId",
                table: "SessionBookings",
                column: "GameSessionId",
                principalTable: "GameSessions",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessionBookings_GameSessions_GameSessionId",
                table: "SessionBookings");

            migrationBuilder.DropIndex(
                name: "IX_SessionBookings_GameSessionId",
                table: "SessionBookings");

            migrationBuilder.DropColumn(
                name: "GameSessionId",
                table: "SessionBookings");
        }
    }
}
