using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardGameLoungeHub.Migrations
{
    /// <inheritdoc />
    public partial class AddCharacterSheetToBooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BackstorySingkat",
                table: "SessionBookings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CharClass",
                table: "SessionBookings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NamaKarakter",
                table: "SessionBookings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NicknamePlayer",
                table: "SessionBookings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Race",
                table: "SessionBookings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Subclass",
                table: "SessionBookings",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BackstorySingkat",
                table: "SessionBookings");

            migrationBuilder.DropColumn(
                name: "CharClass",
                table: "SessionBookings");

            migrationBuilder.DropColumn(
                name: "NamaKarakter",
                table: "SessionBookings");

            migrationBuilder.DropColumn(
                name: "NicknamePlayer",
                table: "SessionBookings");

            migrationBuilder.DropColumn(
                name: "Race",
                table: "SessionBookings");

            migrationBuilder.DropColumn(
                name: "Subclass",
                table: "SessionBookings");
        }
    }
}
