using BoardGameLoungeHub.Exceptions;

namespace BoardGameLoungeHub.Models
{
    public class CampaignBoardGame : BoardGame
    {
        public int EstimasiSesi { get; set; }

        public CampaignBoardGame() { }

        public CampaignBoardGame(int id, string judul, string kategori, string jumlahPemain, int stokTersedia, int estimasiSesi, string difficulty = "Hard / Complex", string gambarUrl = "gloomhaven.jpg", decimal tarifHarian = 45000, string deskripsi = "")
            : base(id, judul, kategori, jumlahPemain, stokTersedia, difficulty, gambarUrl, tarifHarian, deskripsi)
        {
            EstimasiSesi = estimasiSesi;
        }

        public override decimal HitungTarifSewa(string jenisPaket)
        {
            if (jenisPaket.Equals("harian", StringComparison.OrdinalIgnoreCase))
            {
                throw new AturanSewaException($"Game Campaign '{Judul}' tidak tersedia untuk paket Harian. Minimal ambil paket Mingguan atau Bulanan.");
            }

            decimal tarifDasar = base.HitungTarifSewa(jenisPaket);
            return tarifDasar * 0.90m;
        }
    }
}