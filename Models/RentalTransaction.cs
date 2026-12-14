using System.ComponentModel.DataAnnotations;

namespace BoardGameLoungeHub.Models
{
    public class RentalTransaction
    {
        public int Id { get; set; }

        [Required]
        public string Penyewa { get; set; } = string.Empty;

        [Required]
        public string PaketSewa { get; set; } = "Harian";

        public decimal TotalBiaya { get; set; }

        public DateTime TanggalSewa { get; set; } = DateTime.Now;

        public DateTime? TanggalKembali { get; set; }

        // Status: "Sedang Disewa" atau "Dikembalikan"
        public string Status { get; set; } = "Sedang Disewa";

        // Foreign Key ke BoardGame
        public int BoardGameId { get; set; }
        public BoardGame? BoardGame { get; set; }
    }
}