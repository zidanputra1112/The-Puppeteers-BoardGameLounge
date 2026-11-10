using BoardGameLoungeHub.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BoardGameLoungeHub.Controllers
{
    public class BoardGameController : Controller
    {
        private readonly IBoardGameRepository _repository;

        // Dependency Injection repository ke dalam controller
        public BoardGameController(IBoardGameRepository repository)
        {
            _repository = repository;
        }

        // Method Index: Menampilkan daftar seluruh board game (Bab 8)
        public IActionResult Index()
        {
            var games = _repository.GetAllGames();
            return View(games); // Mengirim data game ke file View (Index.cshtml)
        }
    }
}