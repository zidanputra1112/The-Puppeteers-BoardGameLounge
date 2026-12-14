using System.ComponentModel.DataAnnotations;

namespace BoardGameLoungeHub.Models
{
    public class SessionBooking
    {
        public int Id { get; set; }

        [Required]
        public string Pemesan { get; set; } = string.Empty;

        [Required]
        public string TipeBooking { get; set; } = "Open Table";

        [Required]
        public string Keterangan { get; set; } = string.Empty;

        public DateTime TanggalJadwal { get; set; }

        public decimal TotalBiaya { get; set; }

        public DateTime WaktuTransaksi { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Terkonfirmasi";

        // Profil Karakter D&D Player (Khusus Open Table)
        public string? NicknamePlayer { get; set; }
        public string? NamaKarakter { get; set; }
        public string? Race { get; set; }
        public string? CharClass { get; set; }
        public string? Subclass { get; set; }
        public string? BackstorySingkat { get; set; }

        // Foreign Key opsional ke GameSession
        public int? GameSessionId { get; set; }
        public GameSession? GameSession { get; set; }
    }
}