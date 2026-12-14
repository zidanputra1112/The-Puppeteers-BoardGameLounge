using System.ComponentModel.DataAnnotations;

namespace BoardGameLoungeHub.Models
{
    public class GameSession
    {
        public int Id { get; set; }

        [Required]
        public string JudulSesi { get; set; } = string.Empty;

        [Required]
        public string SistemGame { get; set; } = "D&D 5e";

        public string LevelKarakter { get; set; } = "Level 1-3 (Pemula Friendly)";

        public DateTime JadwalMain { get; set; }

        public int KuotaMaksimal { get; set; } = 5;

        public int SlotTerisi { get; set; } = 0;

        public decimal BiayaPerPemain { get; set; } = 50000;

        public string DeskripsiSingkat { get; set; } = string.Empty;

        public int DungeonMasterId { get; set; }
        public DungeonMaster? DungeonMaster { get; set; }

        public ICollection<SessionBooking> Bookings { get; set; } = new List<SessionBooking>();

        // Selalu sinkron dengan jumlah asli peserta yang terdaftar
        public int JumlahTerisiAktual => Bookings != null ? Bookings.Count : SlotTerisi;
        public int SisaKursi => Math.Max(0, KuotaMaksimal - JumlahTerisiAktual);
        public bool Penuh => JumlahTerisiAktual >= KuotaMaksimal;
    }
}