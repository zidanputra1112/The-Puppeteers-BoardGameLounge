using System.ComponentModel.DataAnnotations;
using BoardGameLoungeHub.Exceptions;

namespace BoardGameLoungeHub.Models
{
    public class BoardGame : IRentalRule
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Judul game wajib diisi!")]
        public string Judul { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori wajib diisi!")]
        public string Kategori { get; set; } = string.Empty;

        public string JumlahPemain { get; set; } = string.Empty;

        public string Difficulty { get; set; } = "Medium";

        public string GambarUrl { get; set; } = "puppeteer.png";

        public string Deskripsi { get; set; } = "Belum ada deskripsi untuk permainan ini.";

        [Range(0, 1000000, ErrorMessage = "Tarif harian tidak valid.")]
        public decimal TarifHarian { get; set; } = 25000;

        private int _stokTersedia;
        public int StokTersedia
        {
            get => _stokTersedia;
            set
            {
                if (value < 0)
                {
                    throw new StokTidakValidException("Stok tersedia tidak boleh bernilai negatif!");
                }
                _stokTersedia = value;
            }
        }

        public string StatusKetersediaan => StokTersedia > 0 ? "Tersedia" : "Habis Disewa";

        // Relasi One-to-Many ke Feedback
        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

        public double RataRataRating => Feedbacks != null && Feedbacks.Any()
            ? Math.Round(Feedbacks.Average(f => f.Rating), 1)
            : 0;

        public BoardGame() { }

        public BoardGame(int id, string judul, string kategori, string jumlahPemain, int stokTersedia, string difficulty, string gambarUrl, decimal tarifHarian = 25000, string deskripsi = "")
        {
            Id = id;
            Judul = judul;
            Kategori = kategori;
            JumlahPemain = jumlahPemain;
            StokTersedia = stokTersedia;
            Difficulty = difficulty;
            GambarUrl = gambarUrl;
            TarifHarian = tarifHarian;
            Deskripsi = string.IsNullOrWhiteSpace(deskripsi) ? "Belum ada deskripsi untuk permainan ini." : deskripsi;
        }

        public virtual decimal HitungTarifSewa(string jenisPaket)
        {
            return jenisPaket.ToLower() switch
            {
                "harian" => TarifHarian,
                "mingguan" => TarifHarian * 6,
                "bulanan" => Math.Round((TarifHarian * 50m / 3m) / 1000m) * 1000m,
                _ => throw new AturanSewaException("Jenis paket sewa tidak valid. Pilih Harian, Mingguan, atau Bulanan.")
            };
        }
    }
}