using BoardGameLoungeHub.Factories;
using BoardGameLoungeHub.Repositories;
using BoardGameLoungeHub.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BoardGameLoungeHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BoardGameApiController : ControllerBase
    {
        private readonly IBoardGameRepository _repository;

        public BoardGameApiController(IBoardGameRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] string? search, [FromQuery] string? kategori)
        {
            var games = _repository.GetAllGames(search, kategori);
            return Ok(games);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var game = _repository.GetGameById(id);
            if (game == null) return NotFound(new { message = "Board game tidak ditemukan." });
            return Ok(game);
        }

        [HttpPost]
        public IActionResult Create([FromBody] BoardGameViewModel vm)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var game = BoardGameFactory.CreateBoardGame(
                vm.Judul, vm.Kategori, vm.JumlahPemain,
                vm.StokTersedia, vm.Difficulty, vm.GambarUrl,
                vm.TarifHarian, vm.EstimasiSesi
            );

            _repository.AddGame(game);
            return CreatedAtAction(nameof(GetById), new { id = game.Id }, game);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] BoardGameViewModel vm)
        {
            var existing = _repository.GetGameById(id);
            if (existing == null) return NotFound();

            existing.Judul = vm.Judul;
            existing.Kategori = vm.Kategori;
            existing.JumlahPemain = vm.JumlahPemain;
            existing.Difficulty = vm.Difficulty;
            existing.StokTersedia = vm.StokTersedia;
            existing.TarifHarian = vm.TarifHarian;
            existing.GambarUrl = vm.GambarUrl;

            _repository.UpdateGame(existing);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _repository.GetGameById(id);
            if (existing == null) return NotFound();

            _repository.DeleteGame(id);
            return Ok(new { message = $"Board game '{existing.Judul}' berhasil dihapus." });
        }
    }
}