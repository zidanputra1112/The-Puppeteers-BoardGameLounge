using BoardGameLoungeHub.Models;
using Microsoft.AspNetCore.Mvc;

namespace BoardGameLoungeHub.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Kode otorisasi khusus agar peran sensitif tetap terlindungi saat demo
        private const string KODE_RAHASIA_ADMIN = "ADMIN2026";
        private const string KODE_RAHASIA_DM = "DM2026";

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
            SeedDefaultAccounts();
        }

        private void SeedDefaultAccounts()
        {
            if (!_context.UserAccounts.Any())
            {
                _context.UserAccounts.AddRange(
                    new UserAccount
                    {
                        Username = "admin",
                        DisplayName = "Puppeteer (Admin)",
                        Password = "admin123",
                        Role = "Admin"
                    },
                    new UserAccount
                    {
                        Username = "dm",
                        DisplayName = "DM ZMoody",
                        Password = "dm123",
                        Role = "DM"
                    },
                    new UserAccount
                    {
                        Username = "player",
                        DisplayName = "Adventurer (Player)",
                        Password = "player123",
                        Role = "User"
                    }
                );
                _context.SaveChanges();
            }

            // Pastikan akun DM Astra otomatis tersedia meskipun database sudah terisi sebelumnya
            if (!_context.UserAccounts.Any(u => u.Username == "astra"))
            {
                _context.UserAccounts.Add(new UserAccount
                {
                    Username = "astra",
                    DisplayName = "DM Astra",
                    Password = "astra123",
                    Role = "DM"
                });
                _context.SaveChanges();
            }
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password, string? returnUrl = null)
        {
            var user = _context.UserAccounts.FirstOrDefault(u =>
                u.Username.ToLower() == username.Trim().ToLower() && u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetString("UserRole", user.Role);
                HttpContext.Session.SetString("Username", user.DisplayName);
                TempData["PesanSukses"] = $"Selamat datang kembali, {user.DisplayName}! Login sebagai {(user.Role == "User" ? "Member" : user.Role)}.";
                return RedirectToLocal(returnUrl);
            }

            ViewBag.ErrorLogin = "Username atau password salah! Silakan cek kembali atau daftar akun baru.";
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // HALAMAN REGISTRASI AKUN BARU (Member / DM / Admin)
        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(string username, string displayName, string password,
            string confirmPassword, string rolePilihan, string? kodeOtorisasi, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(displayName) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.ErrorRegister = "Semua kolom wajib diisi!";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.ErrorRegister = "Konfirmasi password tidak cocok!";
                return View();
            }

            bool usernameSudahAda = _context.UserAccounts.Any(u => u.Username.ToLower() == username.Trim().ToLower());
            if (usernameSudahAda)
            {
                ViewBag.ErrorRegister = $"Username '{username.Trim()}' sudah digunakan. Silakan pilih username lain.";
                return View();
            }

            // Validasi Kode Otorisasi jika mendaftar sebagai DM atau Admin
            if (rolePilihan == "Admin" && kodeOtorisasi?.Trim() != KODE_RAHASIA_ADMIN)
            {
                ViewBag.ErrorRegister = "Kode Otorisasi Admin salah! Gunakan kode yang diberikan pengelola.";
                return View();
            }

            if (rolePilihan == "DM" && kodeOtorisasi?.Trim() != KODE_RAHASIA_DM)
            {
                ViewBag.ErrorRegister = "Kode Otorisasi Dungeon Master salah! Gunakan kode guild DM.";
                return View();
            }

            string finalRole = (rolePilihan == "Admin" || rolePilihan == "DM") ? rolePilihan : "User";
            string finalDisplayName = displayName.Trim();

            var akunBaru = new UserAccount
            {
                Username = username.Trim(),
                DisplayName = finalDisplayName,
                Password = password,
                Role = finalRole
            };

            _context.UserAccounts.Add(akunBaru);

            // Jika mendaftar sebagai DM, otomatis buatkan profil/portofolio di daftar Dungeon Master!
            if (finalRole == "DM" && !_context.DungeonMasters.Any(d => d.NamaDM.ToLower() == finalDisplayName.ToLower()))
            {
                _context.DungeonMasters.Add(new DungeonMaster
                {
                    NamaDM = finalDisplayName,
                    SpesialisasiSistem = "D&D 5e (2014)",
                    GayaBermain = "Roleplay & Tactical Combat",
                    Pengalaman = "1+ Tahun",
                    TarifPerSesi = 150000,
                    FotoUrl = "puppeteer.png",
                    Bio = $"Dungeon Master baru di The Puppeteer Lounge ({finalDisplayName}). Silakan edit portofolio ini!",
                    Tersedia = true
                });
            }

            _context.SaveChanges();

            // Langsung login otomatis setelah registrasi berhasil
            HttpContext.Session.SetString("UserRole", akunBaru.Role);
            HttpContext.Session.SetString("Username", akunBaru.DisplayName);
            TempData["PesanSukses"] = $"Pendaftaran berhasil! Selamat datang, {akunBaru.DisplayName} ({(finalRole == "User" ? "Member" : finalRole)}).";

            if (finalRole == "DM")
                return RedirectToAction("Index", "Session");

            return RedirectToLocal(returnUrl);
        }

        // Pintasan Demo 1-Klik untuk Presentasi
        [HttpPost]
        public IActionResult QuickLogin(string role)
        {
            if (role == "Admin")
            {
                HttpContext.Session.SetString("UserRole", "Admin");
                HttpContext.Session.SetString("Username", "Puppeteer (Admin)");
                TempData["PesanSukses"] = "Beralih ke Mode ADMIN (Manajemen katalog & transaksi penuh).";
                return RedirectToAction("Index", "BoardGame");
            }
            else if (role == "DM")
            {
                HttpContext.Session.SetString("UserRole", "DM");
                HttpContext.Session.SetString("Username", "DM ZMoody");
                TempData["PesanSukses"] = "Beralih ke Mode DUNGEON MASTER (Akses buka sesi & kelola meja TTRPG).";
                return RedirectToAction("Index", "Session");
            }
            else
            {
                HttpContext.Session.SetString("UserRole", "User");
                HttpContext.Session.SetString("Username", "Adventurer (Player)");
                TempData["PesanSukses"] = "Beralih ke Mode MEMBER / PLAYER.";
                return RedirectToAction("Index", "BoardGame");
            }
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["PesanSukses"] = "Anda telah keluar dari sesi.";
            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "BoardGame");
        }
    }
}