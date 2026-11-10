using System.ComponentModel.DataAnnotations;

namespace BoardGameLoungeHub.Models
{
    public class BoardGame
    {
        
        public int Id { get; set; }

        [Required(ErrorMessage = "Judul game wajib diisi!")]
        public string Judul { get; set; } = string.Empty;

        public string Kategori { get; set; } = string.Empty;

        public string JumlahPemain { get; set; } = string.Empty;

        
        public string Difficulty { get; set; } = "Medium"; // Default value
        public string GambarUrl { get; set; } = string.Empty;

        
        private int _stokTersedia;

        public int StokTersedia
        {
            get => _stokTersedia;
            set
            {
                if (value < 0)
                {
                    _stokTersedia = 0; // Validasi: stok tidak boleh minus
                }
                else
                {
                    _stokTersedia = value;
                }
            }
        }

        // Constructor Default
        public BoardGame() { }

        // Constructor Berparameter (Bab 3) - Diperbarui dengan Difficulty & GambarUrl
        public BoardGame(int id, string judul, string kategori, string jumlahPemain, int stokTersedia, string difficulty, string gambarUrl)
        {
            Id = id;
            Judul = judul;
            Kategori = kategori;
            JumlahPemain = jumlahPemain;
            StokTersedia = stokTersedia;
            Difficulty = difficulty;
            GambarUrl = gambarUrl;
        }
    }
}