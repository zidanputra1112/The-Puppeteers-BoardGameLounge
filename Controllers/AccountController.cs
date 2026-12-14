using Microsoft.AspNetCore.Mvc;

namespace BoardGameLoungeHub.Controllers
{
    public class AccountController : Controller
    {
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
            if (username == "admin" && password == "admin123")
            {
                HttpContext.Session.SetString("UserRole", "Admin");
                HttpContext.Session.SetString("Username", "Puppeteer (Admin)");
                TempData["PesanSukses"] = "Selamat datang kembali, Admin! Mode manajemen penuh aktif.";
                return RedirectToLocal(returnUrl);
            }
            else if (username == "dm" && password == "dm123")
            {
                HttpContext.Session.SetString("UserRole", "DM");
                HttpContext.Session.SetString("Username", "DM ZMoody");
                TempData["PesanSukses"] = "Login berhasil sebagai Dungeon Master! Anda dapat membuka jadwal sesi baru.";
                return RedirectToLocal(returnUrl);
            }
            else if (username == "player" && password == "player123")
            {
                HttpContext.Session.SetString("UserRole", "User");
                HttpContext.Session.SetString("Username", "Adventurer (Player)");
                TempData["PesanSukses"] = "Login berhasil sebagai Player! Selamat menjelajahi katalog.";
                return RedirectToLocal(returnUrl);
            }

            ViewBag.ErrorLogin = "Username atau password salah! Gunakan akun demo di bawah.";
            ViewBag.ReturnUrl = returnUrl;
            return View();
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