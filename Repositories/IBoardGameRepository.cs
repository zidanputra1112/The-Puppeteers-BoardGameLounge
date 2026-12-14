using BoardGameLoungeHub.Models;

namespace BoardGameLoungeHub.Repositories
{
    public interface IBoardGameRepository
    {
        IEnumerable<BoardGame> GetAllGames(string? search = null, string? kategori = null);
        BoardGame? GetGameById(int id);
        void AddGame(BoardGame game);
        void UpdateGame(BoardGame game);
        void DeleteGame(int id);

        // Feedback & Moderasi
        void AddFeedback(Feedback feedback);
        void DeleteFeedback(int feedbackId);

        // Transaksi Sewa & Pengembalian
        void AddRental(RentalTransaction rental);
        IEnumerable<RentalTransaction> GetAllRentals();
        IEnumerable<RentalTransaction> GetRentalsByUser(string penyewa);
        RentalTransaction? GetRentalById(int id);
        void UpdateRental(RentalTransaction rental);
    }
}