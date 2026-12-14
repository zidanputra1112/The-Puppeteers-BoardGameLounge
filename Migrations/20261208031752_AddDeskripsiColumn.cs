using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardGameLoungeHub.Migrations
{
    /// <inheritdoc />
    public partial class AddDeskripsiColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Deskripsi",
                table: "BoardGames",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Deskripsi",
                table: "BoardGames");
        }
    }
}
