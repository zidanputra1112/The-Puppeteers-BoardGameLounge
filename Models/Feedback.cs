using System.ComponentModel.DataAnnotations;

namespace BoardGameLoungeHub.Models
{
    public class Feedback
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama pemain wajib diisi.")]
        [StringLength(50, ErrorMessage = "Nama maksimal 50 karakter.")]
        public string NamaPengulas { get; set; } = string.Empty;

        [Required]
        [Range(1, 5, ErrorMessage = "Rating harus antara 1 sampai 5 bintang.")]
        public int Rating { get; set; } = 5;

        [Required(ErrorMessage = "Komentar ulasan tidak boleh kosong.")]
        [StringLength(500, ErrorMessage = "Ulasan maksimal 500 karakter.")]
        public string Komentar { get; set; } = string.Empty;

        public DateTime TanggalUlasan { get; set; } = DateTime.Now;

        // Foreign Key ke BoardGame (Relasi One-to-Many)
        public int BoardGameId { get; set; }
        public BoardGame? BoardGame { get; set; }

        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

        public double RataRataRating => Feedbacks != null && Feedbacks.Any()
            ? Math.Round(Feedbacks.Average(f => f.Rating), 1)
            : 0;
    }
}