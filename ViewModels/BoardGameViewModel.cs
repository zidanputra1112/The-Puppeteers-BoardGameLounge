using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace BoardGameLoungeHub.ViewModels
{
    public class BoardGameViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Judul board game wajib diisi.")]
        [Display(Name = "Judul Game")]
        public string Judul { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori wajib dipilih.")]
        [Display(Name = "Kategori")]
        public string Kategori { get; set; } = "Strategy";

        [Required(ErrorMessage = "Jumlah pemain wajib diisi.")]
        [Display(Name = "Jumlah Pemain (cth: 2-4 Orang)")]
        public string JumlahPemain { get; set; } = "2-4 Orang";

        [Required(ErrorMessage = "Tingkat kesulitan wajib dipilih.")]
        [Display(Name = "Tingkat Kesulitan (Difficulty)")]
        public string Difficulty { get; set; } = "Medium";

        [Required(ErrorMessage = "Stok wajib diisi.")]
        [Range(0, 500, ErrorMessage = "Stok tidak boleh bernilai negatif.")]
        [Display(Name = "Stok Tersedia (Unit)")]
        public int StokTersedia { get; set; } = 1;

        [Required(ErrorMessage = "Tarif sewa harian wajib diisi.")]
        [Range(5000, 1000000, ErrorMessage = "Tarif harian minimal Rp 5.000.")]
        [Display(Name = "Tarif Sewa Harian (Rp)")]
        public decimal TarifHarian { get; set; } = 30000;

        [Display(Name = "Deskripsi & Sinopsis Permainan")]
        public string Deskripsi { get; set; } = string.Empty;

        [Display(Name = "Cover Gambar Saat Ini")]
        public string GambarUrl { get; set; } = "puppeteer.png";

        [Display(Name = "Upload Gambar Cover Baru (Opsional)")]
        public IFormFile? GambarFile { get; set; }

        [Range(1, 200, ErrorMessage = "Estimasi sesi minimal 1 sesi.")]
        [Display(Name = "Estimasi Sesi (Khusus Kategori Campaign / RPG)")]
        public int? EstimasiSesi { get; set; }
    }
}