using BoardGameLoungeHub.Models;

namespace BoardGameLoungeHub.Factories
{
    public static class BoardGameFactory
    {
        public static BoardGame CreateBoardGame(
            string judul,
            string kategori,
            string jumlahPemain,
            int stokTersedia,
            string difficulty,
            string gambarUrl,
            decimal tarifHarian,
            int? estimasiSesi = null,
            string deskripsi = "")
        {
            string finalGambar = string.IsNullOrWhiteSpace(gambarUrl) ? "puppeteer.png" : gambarUrl;

            if (kategori.Contains("Campaign", StringComparison.OrdinalIgnoreCase) || (estimasiSesi.HasValue && estimasiSesi.Value > 0))
            {
                return new CampaignBoardGame(
                    id: 0,
                    judul: judul,
                    kategori: kategori,
                    jumlahPemain: jumlahPemain,
                    stokTersedia: stokTersedia,
                    estimasiSesi: estimasiSesi ?? 10,
                    difficulty: difficulty,
                    gambarUrl: finalGambar,
                    tarifHarian: tarifHarian,
                    deskripsi: deskripsi
                );
            }

            return new BoardGame(
                id: 0,
                judul: judul,
                kategori: kategori,
                jumlahPemain: jumlahPemain,
                stokTersedia: stokTersedia,
                difficulty: difficulty,
                gambarUrl: finalGambar,
                tarifHarian: tarifHarian,
                deskripsi: deskripsi
            );
        }
    }
}