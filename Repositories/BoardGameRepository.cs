using BoardGameLoungeHub.Models;
using Microsoft.EntityFrameworkCore;

namespace BoardGameLoungeHub.Repositories
{
    public class BoardGameRepository : IBoardGameRepository
    {
        private readonly ApplicationDbContext _context;

        public BoardGameRepository(ApplicationDbContext context)
        {
            _context = context;
            SeedInitialData();
        }

        private void SeedInitialData()
        {
            if (!_context.BoardGames.Any())
            {
                _context.BoardGames.AddRange(
                    new BoardGame(0, "Catan", "Strategy", "3-4 Orang", 5, "Medium", "Catan.png", 30000,
                        "Jadilah perintis di pulau Catan yang kaya sumber daya. Bangun pemukiman, jalan, dan kota melalui strategi perdagangan serta negosiasi antar pemain."),
                    new BoardGame(0, "Ticket to Ride", "Family", "2-5 Orang", 8, "Easy", "tickettoride.jpg", 25000,
                        "Petualangan membangun jalur kereta api lintas benua. Kumpulkan kartu gerbong, klaim rute antar kota, dan selesaikan tiket tujuan sebelum lawan menutup jalurmu."),
                    new CampaignBoardGame(0, "Gloomhaven", "Campaign / RPG", "1-4 Orang", 2, 25, "Hard / Complex", "gloomhaven.jpg", 50000,
                        "Board game tactical combat bertema dark fantasy dengan dunia yang terus berkembang. Setiap keputusan pemain membuka skenario baru dan mengubah alur cerita kampanye secara permanen.")
                );
                _context.SaveChanges();
            }
        }

        public IEnumerable<BoardGame> GetAllGames(string? search = null, string? kategori = null)
        {
            var query = _context.BoardGames
                .Include(g => g.Feedbacks)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(g => g.Judul.ToLower().Contains(search.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(kategori))
            {
                query = query.Where(g => g.Kategori == kategori);
            }

            return query.OrderBy(g => g.Judul).ToList();
        }

        public BoardGame? GetGameById(int id)
        {
            return _context.BoardGames
                .Include(g => g.Feedbacks)
                .FirstOrDefault(g => g.Id == id);
        }

        public void AddGame(BoardGame game)
        {
            _context.BoardGames.Add(game);
            _context.SaveChanges();
        }

        public void UpdateGame(BoardGame game)
        {
            var existing = _context.BoardGames.FirstOrDefault(g => g.Id == game.Id);
            if (existing != null)
            {
                existing.Judul = game.Judul;
                existing.Kategori = game.Kategori;
                existing.JumlahPemain = game.JumlahPemain;
                existing.Difficulty = game.Difficulty;
                existing.StokTersedia = game.StokTersedia;
                existing.TarifHarian = game.TarifHarian;
                existing.GambarUrl = game.GambarUrl;
                existing.Deskripsi = game.Deskripsi;

                if (existing is CampaignBoardGame existingCb && game is CampaignBoardGame updatedCb)
                {
                    existingCb.EstimasiSesi = updatedCb.EstimasiSesi;
                }

                _context.SaveChanges();
            }
        }

        public void DeleteGame(int id)
        {
            var game = GetGameById(id);
            if (game != null)
            {
                _context.BoardGames.Remove(game);
                _context.SaveChanges();
            }
        }

        public void AddFeedback(Feedback feedback)
        {
            _context.Feedbacks.Add(feedback);
            _context.SaveChanges();
        }

        public void DeleteFeedback(int feedbackId)
        {
            var fb = _context.Feedbacks.FirstOrDefault(f => f.Id == feedbackId);
            if (fb != null)
            {
                _context.Feedbacks.Remove(fb);
                _context.SaveChanges();
            }
        }

        public void AddRental(RentalTransaction rental)
        {
            _context.RentalTransactions.Add(rental);
            _context.SaveChanges();
        }

        public IEnumerable<RentalTransaction> GetAllRentals()
        {
            return _context.RentalTransactions
                .Include(r => r.BoardGame)
                .OrderByDescending(r => r.TanggalSewa)
                .ToList();
        }

        public IEnumerable<RentalTransaction> GetRentalsByUser(string penyewa)
        {
            return _context.RentalTransactions
                .Include(r => r.BoardGame)
                .Where(r => r.Penyewa == penyewa)
                .OrderByDescending(r => r.TanggalSewa)
                .ToList();
        }

        public RentalTransaction? GetRentalById(int id)
        {
            return _context.RentalTransactions
                .Include(r => r.BoardGame)
                .FirstOrDefault(r => r.Id == id);
        }

        public void UpdateRental(RentalTransaction rental)
        {
            _context.RentalTransactions.Update(rental);
            _context.SaveChanges();
        }
    }
}