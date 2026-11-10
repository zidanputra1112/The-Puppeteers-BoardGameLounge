using BoardGameLoungeHub.Models;
using System.Collections.Generic;

namespace BoardGameLoungeHub.Repositories
{
    public interface IBoardGameRepository
    {
        IEnumerable<BoardGame> GetAllGames();
        BoardGame GetGameById(int id);
        void AddGame(BoardGame game);
        void UpdateGame(BoardGame game);
        void DeleteGame(int id);
    }
}