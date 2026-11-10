using BoardGameLoungeHub.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace BoardGameLoungeHub.Repositories
{
    public class BoardGameRepository : IBoardGameRepository
    {
        private readonly string _filePath;
        private List<BoardGame> _games;

        public BoardGameRepository()
        {
            // Tentukan jalur penyimpanan file JSON (Bab 7 - File I/O)
            _filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "game_data.json");

            // Pastikan folder "Data" ada dan aman dari null (Memperbaiki warning null)
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Muat data dari file saat aplikasi dimulai
            _games = LoadFromFile();

            // Jika file masih kosong, masukkan data awal (Seed Data dengan Difficulty & GambarUrl)
            if (!_games.Any())
            {
                _games = new List<BoardGame>
                {
                    new BoardGame(1, "Catan", "Strategy", "3-4 Orang", 5, "Medium", "Catan.png"),
                    new BoardGame(2, "Ticket to Ride", "Family", "2-5 Orang", 8, "Easy", "tickettoride.jpg"),
                    // Sesuaikan juga constructor CampaignBoardGame jika butuh parameter tambahan
                    new CampaignBoardGame(3, "Gloomhaven", "Campaign / RPG", "1-4 Orang", 2, 25)
                    {
                        Difficulty = "Hard / Complex",
                        GambarUrl = "gloomhaven.jpg"
                    }
                };
                SaveToFile();
            }
        }

        public IEnumerable<BoardGame> GetAllGames()
        {
            // Menggunakan LINQ untuk mengurutkan daftar game berdasarkan Judul (Bab 6)
            return _games.OrderBy(g => g.Judul);
        }

        // PERBAIKAN: Menggunakan BoardGame? (nullable) karena bisa saja data tidak ditemukan
        public BoardGame? GetGameById(int id)
        {
            // Menggunakan LINQ FirstOrDefault untuk mencari data berdasarkan ID (Bab 6)
            return _games.FirstOrDefault(g => g.Id == id);
        }

        public void AddGame(BoardGame game)
        {
            // Auto-increment ID sederhana
            game.Id = _games.Any() ? _games.Max(g => g.Id) + 1 : 1;
            _games.Add(game);
            SaveToFile();
        }

        public void UpdateGame(BoardGame game)
        {
            var existing = GetGameById(game.Id);
            if (existing != null)
            {
                existing.Judul = game.Judul;
                existing.Kategori = game.Kategori;
                existing.JumlahPemain = game.JumlahPemain;
                existing.StokTersedia = game.StokTersedia;
                existing.Difficulty = game.Difficulty;       // <-- Diperbarui
                existing.GambarUrl = game.GambarUrl;         // <-- Diperbarui

                if (existing is CampaignBoardGame cb && game is CampaignBoardGame newCb)
                {
                    cb.EstimasiSesi = newCb.EstimasiSesi;
                }
                SaveToFile();
            }
        }

        public void DeleteGame(int id)
        {
            var game = GetGameById(id);
            if (game != null)
            {
                _games.Remove(game);
                SaveToFile();
            }
        }

        // --- Metode File I/O (Bab 7) ---
        private List<BoardGame> LoadFromFile()
        {
            if (!File.Exists(_filePath))
            {
                return new List<BoardGame>();
            }

            var json = File.ReadAllText(_filePath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            return JsonSerializer.Deserialize<List<BoardGame>>(json, options) ?? new List<BoardGame>();
        }

        private void SaveToFile()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(_games, options);
            File.WriteAllText(_filePath, json);
        }
    }
}