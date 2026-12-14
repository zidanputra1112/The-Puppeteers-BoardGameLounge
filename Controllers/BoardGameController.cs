using BoardGameLoungeHub.Exceptions;
using BoardGameLoungeHub.Factories;
using BoardGameLoungeHub.Models;
using BoardGameLoungeHub.Repositories;
using BoardGameLoungeHub.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BoardGameLoungeHub.Controllers
{
    public class BoardGameController : Controller
    {
        private readonly IBoardGameRepository _repository;
        private readonly IWebHostEnvironment _env;

        public BoardGameController(IBoardGameRepository repository, IWebHostEnvironment env)
        {
            _repository = repository;
            _env = env;
        }

        private bool IsAdmin() => HttpContext.Session.GetString("UserRole") == "Admin";

        private bool SudahLogin()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return role == "User" || role == "DM" || role == "Admin";
        }

        private IActionResult TolakAksesNonAdmin()
        {
            TempData["PesanError"] = "Akses ditolak! Halaman atau aksi ini khusus untuk Admin.";
            return RedirectToAction("Login", "Account");
        }

        private async Task<string> SimpanGambarAsync(IFormFile? file, string fallbackNamaFile)
        {
            if (file == null || file.Length == 0)
            {
                return string.IsNullOrWhiteSpace(fallbackNamaFile) ? "puppeteer.png" : fallbackNamaFile;
            }

            string folderImages = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(folderImages)) Directory.CreateDirectory(folderImages);

            string namaFileUnik = $"{Guid.NewGuid():N}_{Path.GetFileName(file.FileName)}";
            string pathLengkap = Path.Combine(folderImages, namaFileUnik);

            using (var stream = new FileStream(pathLengkap, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return namaFileUnik;
        }

        // READ + Search & Filter
        public IActionResult Index(string? search, string? kategori)
        {
            ViewBag.Search = search;
            ViewBag.Kategori = kategori;
            var games = _repository.GetAllGames(search, kategori);
            return View(games);
        }

        // DETAILS + Pilihan 3 Paket Sewa
        public IActionResult Details(int id, string paket = "Harian")
        {
            var game = _repository.GetGameById(id);
            if (game == null) return NotFound();

            ViewBag.PaketDipilih = paket;
            IRentalRule rule = game;

            ViewBag.HargaMingguan = rule.HitungTarifSewa("Mingguan");
            ViewBag.HargaBulanan = rule.HitungTarifSewa("Bulanan");

            try { ViewBag.HargaHarian = rule.HitungTarifSewa("Harian"); }
            catch (AturanSewaException) { ViewBag.HargaHarian = null; }

            try { ViewBag.TotalTarif = rule.HitungTarifSewa(paket); }
            catch (AturanSewaException ex) { ViewBag.ErrorSewa = ex.Message; }

            return View(game);
        }

        // PROSES SEWA (Mengurangi Stok & Mencatat ke Riwayat Transaksi)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sewa(int id, string paket)
        {
            if (!SudahLogin())
            {
                TempData["PesanError"] = "Silakan login terlebih dahulu sebagai Member atau Admin untuk menyewa!";
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Details", "BoardGame", new { id, paket }) });
            }

            var game = _repository.GetGameById(id);
            if (game == null) return NotFound();

            try
            {
                IRentalRule rule = game;
                decimal totalBayar = rule.HitungTarifSewa(paket);

                // Kurangi stok
                game.StokTersedia -= 1;
                _repository.UpdateGame(game);

                // Catat transaksi sewa
                string namaPenyewa = HttpContext.Session.GetString("Username") ?? "Member";
                var transaksi = new RentalTransaction
                {
                    BoardGameId = game.Id,
                    Penyewa = namaPenyewa,
                    PaketSewa = paket,
                    TotalBiaya = totalBayar,
                    TanggalSewa = DateTime.Now,
                    Status = "Sedang Disewa"
                };
                _repository.AddRental(transaksi);

                TempData["PesanSukses"] = $"Berhasil menyewa '{game.Judul}' (Paket {paket}) senilai Rp {totalBayar:N0}. Cek status di menu Sewaan Saya!";
            }
            catch (AturanSewaException ex)
            {
                TempData["PesanError"] = ex.Message;
            }
            catch (StokTidakValidException)
            {
                TempData["PesanError"] = $"Maaf, stok '{game.Judul}' saat ini sedang habis disewa!";
            }

            return RedirectToAction(nameof(Details), new { id, paket });
        }

        // HALAMAN RIWAYAT SEWA (Member melihat milik sendiri, Admin melihat semua)
        public IActionResult RiwayatSewa()
        {
            if (!SudahLogin())
            {
                TempData["PesanError"] = "Silakan login untuk melihat riwayat penyewaan.";
                return RedirectToAction("Login", "Account");
            }

            string currentUser = HttpContext.Session.GetString("Username") ?? "";
            var daftarSewa = IsAdmin()
                ? _repository.GetAllRentals()
                : _repository.GetRentalsByUser(currentUser);

            return View(daftarSewa);
        }

        // PROSES PENGEMBALIAN GAME (Menambah stok kembali +1)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Kembalikan(int rentalId)
        {
            if (!SudahLogin()) return RedirectToAction("Login", "Account");

            var rental = _repository.GetRentalById(rentalId);
            if (rental == null) return NotFound();

            string currentUser = HttpContext.Session.GetString("Username") ?? "";
            if (!IsAdmin() && rental.Penyewa != currentUser)
            {
                TempData["PesanError"] = "Anda tidak berhak mengembalikan transaksi milik orang lain.";
                return RedirectToAction(nameof(RiwayatSewa));
            }

            if (rental.Status == "Sedang Disewa")
            {
                rental.Status = "Dikembalikan";
                rental.TanggalKembali = DateTime.Now;
                _repository.UpdateRental(rental);

                if (rental.BoardGame != null)
                {
                    rental.BoardGame.StokTersedia += 1;
                    _repository.UpdateGame(rental.BoardGame);
                }

                TempData["PesanSukses"] = $"Game '{rental.BoardGame?.Judul}' telah dikembalikan. Stok otomatis bertambah +1!";
            }

            return RedirectToAction(nameof(RiwayatSewa));
        }

        // QUICK RESTOCK +1 (Khusus Admin dari Katalog)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult QuickRestock(int id)
        {
            if (!IsAdmin()) return TolakAksesNonAdmin();

            var game = _repository.GetGameById(id);
            if (game != null)
            {
                game.StokTersedia += 1;
                _repository.UpdateGame(game);
                TempData["PesanSukses"] = $"Stok '{game.Judul}' berhasil ditambah +1 (Total: {game.StokTersedia} unit).";
            }
            return RedirectToAction(nameof(Index));
        }

        // PROSES TAMBAH FEEDBACK / ULASAN (Khusus Member & Admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TambahFeedback(int boardGameId, string namaPengulas, int rating, string komentar)
        {
            if (!SudahLogin())
            {
                TempData["PesanError"] = "Silakan login terlebih dahulu untuk menulis ulasan!";
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Details", "BoardGame", new { id = boardGameId }) });
            }

            var game = _repository.GetGameById(boardGameId);
            if (game == null) return NotFound();

            if (string.IsNullOrWhiteSpace(namaPengulas) || string.IsNullOrWhiteSpace(komentar) || rating < 1 || rating > 5)
            {
                TempData["PesanError"] = "Nama, rating (1-5), dan komentar ulasan wajib diisi dengan benar.";
                return RedirectToAction(nameof(Details), new { id = boardGameId });
            }

            var feedback = new Feedback
            {
                BoardGameId = boardGameId,
                NamaPengulas = namaPengulas.Trim(),
                Rating = rating,
                Komentar = komentar.Trim(),
                TanggalUlasan = DateTime.Now
            };

            _repository.AddFeedback(feedback);
            TempData["PesanSukses"] = "Terima kasih! Ulasan dan rating Anda berhasil ditambahkan.";
            return RedirectToAction(nameof(Details), new { id = boardGameId });
        }

        // HAPUS ULASAN / MODERASI (Khusus Admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult HapusFeedback(int feedbackId, int boardGameId)
        {
            if (!IsAdmin()) return TolakAksesNonAdmin();

            _repository.DeleteFeedback(feedbackId);
            TempData["PesanSukses"] = "Ulasan berhasil dihapus oleh Admin (Moderasi).";
            return RedirectToAction(nameof(Details), new { id = boardGameId });
        }

        // CREATE (GET) - Khusus Admin
        public IActionResult Create()
        {
            if (!IsAdmin()) return TolakAksesNonAdmin();
            return View(new BoardGameViewModel());
        }

        // CREATE (POST) - Khusus Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BoardGameViewModel vm)
        {
            if (!IsAdmin()) return TolakAksesNonAdmin();

            if (ModelState.IsValid)
            {
                try
                {
                    string namaGambar = await SimpanGambarAsync(vm.GambarFile, vm.GambarUrl);

                    var newGame = BoardGameFactory.CreateBoardGame(
                        vm.Judul, vm.Kategori, vm.JumlahPemain,
                        vm.StokTersedia, vm.Difficulty, namaGambar,
                        vm.TarifHarian, vm.EstimasiSesi, vm.Deskripsi
                    );

                    _repository.AddGame(newGame);
                    TempData["PesanSukses"] = $"Board game '{newGame.Judul}' berhasil ditambahkan ke katalog!";
                    return RedirectToAction(nameof(Index));
                }
                catch (StokTidakValidException ex)
                {
                    ModelState.AddModelError("StokTersedia", ex.Message);
                }
            }
            return View(vm);
        }

        // EDIT (GET) - Khusus Admin
        public IActionResult Edit(int id)
        {
            if (!IsAdmin()) return TolakAksesNonAdmin();

            var game = _repository.GetGameById(id);
            if (game == null) return NotFound();

            var vm = new BoardGameViewModel
            {
                Id = game.Id,
                Judul = game.Judul,
                Kategori = game.Kategori,
                JumlahPemain = game.JumlahPemain,
                Difficulty = game.Difficulty,
                StokTersedia = game.StokTersedia,
                TarifHarian = game.TarifHarian,
                GambarUrl = game.GambarUrl,
                Deskripsi = game.Deskripsi,
                EstimasiSesi = (game is CampaignBoardGame cb) ? cb.EstimasiSesi : null
            };

            return View(vm);
        }

        // EDIT (POST) - Khusus Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BoardGameViewModel vm)
        {
            if (!IsAdmin()) return TolakAksesNonAdmin();
            if (id != vm.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                var existing = _repository.GetGameById(id);
                if (existing == null) return NotFound();

                try
                {
                    string namaGambar = await SimpanGambarAsync(vm.GambarFile, vm.GambarUrl);

                    existing.Judul = vm.Judul;
                    existing.Kategori = vm.Kategori;
                    existing.JumlahPemain = vm.JumlahPemain;
                    existing.Difficulty = vm.Difficulty;
                    existing.StokTersedia = vm.StokTersedia;
                    existing.TarifHarian = vm.TarifHarian;
                    existing.GambarUrl = namaGambar;
                    existing.Deskripsi = string.IsNullOrWhiteSpace(vm.Deskripsi)
                        ? "Belum ada deskripsi untuk permainan ini."
                        : vm.Deskripsi;

                    if (existing is CampaignBoardGame cb && vm.EstimasiSesi.HasValue)
                    {
                        cb.EstimasiSesi = vm.EstimasiSesi.Value;
                    }

                    _repository.UpdateGame(existing);
                    TempData["PesanSukses"] = $"Perubahan pada '{existing.Judul}' berhasil disimpan.";
                    return RedirectToAction(nameof(Index));
                }
                catch (StokTidakValidException ex)
                {
                    ModelState.AddModelError("StokTersedia", ex.Message);
                }
            }
            return View(vm);
        }

        // DELETE (GET) - Khusus Admin
        public IActionResult Delete(int id)
        {
            if (!IsAdmin()) return TolakAksesNonAdmin();

            var game = _repository.GetGameById(id);
            if (game == null) return NotFound();
            return View(game);
        }

        // DELETE (POST) - Khusus Admin
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsAdmin()) return TolakAksesNonAdmin();

            _repository.DeleteGame(id);
            TempData["PesanSukses"] = "Board game berhasil dihapus dari katalog.";
            return RedirectToAction(nameof(Index));
        }
    }
}