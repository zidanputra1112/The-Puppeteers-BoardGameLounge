using System.ComponentModel.DataAnnotations;

namespace BoardGameLoungeHub.Models
{
    public class DungeonMaster
    {
        public int Id { get; set; }

        [Required]
        public string NamaDM { get; set; } = string.Empty;

        [Required]
        public string SpesialisasiSistem { get; set; } = "D&D 5e (2014)";

        public string GayaBermain { get; set; } = "Roleplay & Tactical Combat";

        public string Pengalaman { get; set; } = "3+ Tahun";

        public decimal TarifPerSesi { get; set; } = 150000;

        public string FotoUrl { get; set; } = "puppeteer.png";

        public string Bio { get; set; } = string.Empty;

        public bool Tersedia { get; set; } = true;
    }
}