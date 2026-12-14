using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardGameLoungeHub.Migrations
{
    /// <inheritdoc />
    public partial class AddDmAndSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "BoardGames");

            migrationBuilder.DropColumn(
                name: "EstimasiSesi",
                table: "BoardGames");

            migrationBuilder.CreateTable(
                name: "DungeonMasters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NamaDM = table.Column<string>(type: "TEXT", nullable: false),
                    SpesialisasiSistem = table.Column<string>(type: "TEXT", nullable: false),
                    GayaBermain = table.Column<string>(type: "TEXT", nullable: false),
                    Pengalaman = table.Column<string>(type: "TEXT", nullable: false),
                    TarifPerSesi = table.Column<decimal>(type: "TEXT", nullable: false),
                    FotoUrl = table.Column<string>(type: "TEXT", nullable: false),
                    Bio = table.Column<string>(type: "TEXT", nullable: false),
                    Tersedia = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DungeonMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SessionBookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Pemesan = table.Column<string>(type: "TEXT", nullable: false),
                    TipeBooking = table.Column<string>(type: "TEXT", nullable: false),
                    Keterangan = table.Column<string>(type: "TEXT", nullable: false),
                    TanggalJadwal = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalBiaya = table.Column<decimal>(type: "TEXT", nullable: false),
                    WaktuTransaksi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionBookings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GameSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    JudulSesi = table.Column<string>(type: "TEXT", nullable: false),
                    SistemGame = table.Column<string>(type: "TEXT", nullable: false),
                    LevelKarakter = table.Column<string>(type: "TEXT", nullable: false),
                    JadwalMain = table.Column<DateTime>(type: "TEXT", nullable: false),
                    KuotaMaksimal = table.Column<int>(type: "INTEGER", nullable: false),
                    SlotTerisi = table.Column<int>(type: "INTEGER", nullable: false),
                    BiayaPerPemain = table.Column<decimal>(type: "TEXT", nullable: false),
                    DeskripsiSingkat = table.Column<string>(type: "TEXT", nullable: false),
                    DungeonMasterId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GameSessions_DungeonMasters_DungeonMasterId",
                        column: x => x.DungeonMasterId,
                        principalTable: "DungeonMasters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GameSessions_DungeonMasterId",
                table: "GameSessions",
                column: "DungeonMasterId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameSessions");

            migrationBuilder.DropTable(
                name: "SessionBookings");

            migrationBuilder.DropTable(
                name: "DungeonMasters");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "BoardGames",
                type: "TEXT",
                maxLength: 21,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "EstimasiSesi",
                table: "BoardGames",
                type: "INTEGER",
                nullable: true);
        }
    }
}
