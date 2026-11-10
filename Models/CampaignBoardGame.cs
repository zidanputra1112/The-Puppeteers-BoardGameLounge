namespace BoardGameLoungeHub.Models
{
    public class CampaignBoardGame : BoardGame
    {
        public int EstimasiSesi { get; set; }

        // Tambahkan parameter difficulty dan gambarUrl di constructor ini lalu teruskan ke base(...)
        public CampaignBoardGame(int id, string judul, string kategori, string jumlahPemain, int stokTersedia, int estimasiSesi, string difficulty = "Hard / Complex", string gambarUrl = "gloomhaven.jpg")
            : base(id, judul, kategori, jumlahPemain, stokTersedia, difficulty, gambarUrl)
        {
            EstimasiSesi = estimasiSesi;
        }
    }
}