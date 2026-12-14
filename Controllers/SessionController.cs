using BoardGameLoungeHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoardGameLoungeHub.Controllers
{
    public class SessionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SessionController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
            SeedInitialData();
        }

        private bool IsAdmin() => HttpContext.Session.GetString("UserRole") == "Admin";
        private bool IsDM() => HttpContext.Session.GetString("UserRole") == "DM";
        private bool BisaKelolaSesi() => IsAdmin() || IsDM();
        private string CurrentUsername() => HttpContext.Session.GetString("Username") ?? "";

        private bool SudahLogin()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return role == "User" || role == "DM" || role == "Admin";
        }

        private bool PunyaAksesEditSesi(GameSession sesi)
        {
            if (IsAdmin()) return true;
            if (IsDM() && sesi.DungeonMaster != null)
            {
                return sesi.DungeonMaster.NamaDM.Equals(CurrentUsername(), StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }

        private bool PunyaAksesEditDM(DungeonMaster dm)
        {
            if (IsAdmin()) return true;
            if (IsDM())
            {
                return dm.NamaDM.Equals(CurrentUsername(), StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }

        private void SeedInitialData()
        {
            if (!_context.DungeonMasters.Any())
            {
                var dm1 = new DungeonMaster
                {
                    NamaDM = "DM ZMoody",
                    SpesialisasiSistem = "D&D 5e (2014) • Homebrew",
                    GayaBermain = "Dark Fantasy, Heavy Roleplay & Tactical",
                    Pengalaman = "5 Tahun",
                    TarifPerSesi = 200000,
                    FotoUrl = "puppeteer.png",
                    Bio = "Spesialis kampanye dark fantasy dan misteri dengan peta taktis kustom serta narasi imersif.",
                    Tersedia = true
                };

                var dm2 = new DungeonMaster
                {
                    NamaDM = "DM Astra",
                    SpesialisasiSistem = "D&D 5e • Call of Cthulhu",
                    GayaBermain = "Beginner Friendly & Mystery",
                    Pengalaman = "3 Tahun",
                    TarifPerSesi = 150000,
                    FotoUrl = "puppeteer.png",
                    Bio = "Sangat ramah untuk pemain baru! Membantu pembuatan karakter dari nol hingga siap berpetualang.",
                    Tersedia = true
                };

                _context.DungeonMasters.AddRange(dm1, dm2);
                _context.SaveChanges();

                _context.GameSessions.AddRange(
                    new GameSession
                    {
                        JudulSesi = "Shadows Over Al-Qunuth (One-Shot)",
                        SistemGame = "D&D 5e (2014)",
                        LevelKarakter = "Level 8 (Pre-gen tersedia)",
                        JadwalMain = DateTime.Now.AddDays(3).Date.AddHours(19),
                        KuotaMaksimal = 5,
                        SlotTerisi = 2,
                        BiayaPerPemain = 50000,
                        DungeonMasterId = dm1.Id,
                        DeskripsiSingkat = "Ekspedisi melintasi badai pasir Al-Qunuth untuk mengungkap artefak kuno sebelum fajar tiba."
                    },
                    new GameSession
                    {
                        JudulSesi = "Pengenalan D&D: Tavern Trouble",
                        SistemGame = "D&D 5e (2014)",
                        LevelKarakter = "Level 1 (Khusus Pemula)",
                        JadwalMain = DateTime.Now.AddDays(5).Date.AddHours(14),
                        KuotaMaksimal = 6,
                        SlotTerisi = 1,
                        BiayaPerPemain = 35000,
                        DungeonMasterId = dm2.Id,
                        DeskripsiSingkat = "Sesi pengenalan mekanik dasar d20, roleplay, dan pertarungan ringan untuk pemula."
                    }
                );
                _context.SaveChanges();
            }

            if (!_context.SessionBookings.Any() && _context.GameSessions.Any())
            {
                var sessions = _context.GameSessions.Include(s => s.DungeonMaster).ToList();
                var sesi1 = sessions.FirstOrDefault();
                if (sesi1 != null)
                {
                    _context.SessionBookings.AddRange(
                        new SessionBooking
                        {
                            GameSessionId = sesi1.Id,
                            Pemesan = "Raka",
                            NicknamePlayer = "Raka",
                            NamaKarakter = "Kaelen Vance",
                            Race = "Wood Elf",
                            CharClass = "Ranger",
                            Subclass = "Hunter",
                            BackstorySingkat = "Pemandu gurun yang mencari jejak kafilahnya yang hilang di badai Al-Qunuth.",
                            TipeBooking = "Open Table",
                            Keterangan = $"{sesi1.JudulSesi} (DM: {sesi1.DungeonMaster?.NamaDM})",
                            TanggalJadwal = sesi1.JadwalMain,
                            TotalBiaya = sesi1.BiayaPerPemain,
                            Status = "Kursi Dipesan"
                        },
                        new SessionBooking
                        {
                            GameSessionId = sesi1.Id,
                            Pemesan = "Nadia",
                            NicknamePlayer = "Nadia",
                            NamaKarakter = "Lyra Dawnbringer",
                            Race = "High Elf",
                            CharClass = "Cleric",
                            Subclass = "Light Domain",
                            BackstorySingkat = "Pendeta cahaya yang membawa lentera suci untuk mengusir kegelapan kuno.",
                            TipeBooking = "Open Table",
                            Keterangan = $"{sesi1.JudulSesi} (DM: {sesi1.DungeonMaster?.NamaDM})",
                            TanggalJadwal = sesi1.JadwalMain,
                            TotalBiaya = sesi1.BiayaPerPemain,
                            Status = "Kursi Dipesan"
                        }
                    );
                    sesi1.SlotTerisi = 2;
                }

                if (sessions.Count > 1)
                {
                    var sesi2 = sessions[1];
                    _context.SessionBookings.Add(new SessionBooking
                    {
                        GameSessionId = sesi2.Id,
                        Pemesan = "Bima",
                        NicknamePlayer = "Bima",
                        NamaKarakter = "Borin Stonehelm",
                        Race = "Mountain Dwarf",
                        CharClass = "Fighter",
                        Subclass = "Belum Ada Subclass (Level 1-2)",
                        BackstorySingkat = "Pandai besi muda yang baru pertama kali meninggalkan bengkel untuk berpetualang.",
                        TipeBooking = "Open Table",
                        Keterangan = $"{sesi2.JudulSesi} (DM: {sesi2.DungeonMaster?.NamaDM})",
                        TanggalJadwal = sesi2.JadwalMain,
                        TotalBiaya = sesi2.BiayaPerPemain,
                        Status = "Kursi Dipesan"
                    });
                    sesi2.SlotTerisi = 1;
                }

                _context.SaveChanges();
            }
        }

        public IActionResult Index()
        {
            ViewBag.DaftarDM = _context.DungeonMasters.ToList();
            ViewBag.DaftarSesi = _context.GameSessions
                .Include(s => s.DungeonMaster)
                .Include(s => s.Bookings)
                .OrderBy(s => s.JadwalMain)
                .ToList();

            if (SudahLogin())
            {
                string user = CurrentUsername();
                ViewBag.BookingSaya = BisaKelolaSesi()
                    ? _context.SessionBookings.OrderByDescending(b => b.WaktuTransaksi).ToList()
                    : _context.SessionBookings.Where(b => b.Pemesan == user).OrderByDescending(b => b.WaktuTransaksi).ToList();
            }

            return View();
        }

        // GABUNG SESI OPEN TABLE DENGAN FORM KARAKTER D&D
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GabungSesi(int sessionId, string nicknamePlayer, string namaKarakter,
            string racePilihan, string? raceCustom,
            string classPilihan, string? classCustom,
            string subclassPilihan, string? subclassCustom,
            string? backstorySingkat)
        {
            if (!SudahLogin())
            {
                TempData["PesanError"] = "Silakan login terlebih dahulu untuk bergabung ke meja permainan!";
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Session") });
            }

            var sesi = _context.GameSessions
                .Include(s => s.DungeonMaster)
                .Include(s => s.Bookings)
                .FirstOrDefault(s => s.Id == sessionId);

            if (sesi == null) return NotFound();

            if (sesi.Penuh)
            {
                TempData["PesanError"] = $"Maaf, kursi untuk sesi '{sesi.JudulSesi}' sudah penuh!";
                return RedirectToAction(nameof(Index));
            }

            string pemesan = CurrentUsername();

            if (sesi.Bookings.Any(b => b.Pemesan == pemesan))
            {
                TempData["PesanError"] = $"Anda sudah terdaftar di meja '{sesi.JudulSesi}'!";
                return RedirectToAction(nameof(Index));
            }

            // Tentukan hasil akhir pilihan PHB vs Homebrew (Lainnya)
            string finalRace = racePilihan == "Lainnya" && !string.IsNullOrWhiteSpace(raceCustom)
                ? $"{raceCustom.Trim()} (Homebrew)" : racePilihan;

            string finalClass = classPilihan == "Lainnya" && !string.IsNullOrWhiteSpace(classCustom)
                ? $"{classCustom.Trim()} (Homebrew)" : classPilihan;

            string finalSubclass = (subclassPilihan == "Lainnya" || classPilihan == "Lainnya") && !string.IsNullOrWhiteSpace(subclassCustom)
                ? $"{subclassCustom.Trim()} (Homebrew)"
                : (string.IsNullOrWhiteSpace(subclassPilihan) ? "Belum Ada Subclass" : subclassPilihan);

            _context.SessionBookings.Add(new SessionBooking
            {
                GameSessionId = sesi.Id,
                Pemesan = pemesan,
                NicknamePlayer = string.IsNullOrWhiteSpace(nicknamePlayer) ? pemesan : nicknamePlayer.Trim(),
                NamaKarakter = string.IsNullOrWhiteSpace(namaKarakter) ? "Unnamed Adventurer" : namaKarakter.Trim(),
                Race = finalRace,
                CharClass = finalClass,
                Subclass = finalSubclass,
                BackstorySingkat = string.IsNullOrWhiteSpace(backstorySingkat) ? "Tidak ada backstory." : backstorySingkat.Trim(),
                TipeBooking = "Open Table",
                Keterangan = $"{sesi.JudulSesi} • Char: {namaKarakter} ({finalRace} {finalClass})",
                TanggalJadwal = sesi.JadwalMain,
                TotalBiaya = sesi.BiayaPerPemain,
                Status = "Kursi Dipesan"
            });

            sesi.SlotTerisi = sesi.Bookings.Count + 1;
            _context.SaveChanges();

            TempData["PesanSukses"] = $"Berhasil bergabung ke '{sesi.JudulSesi}' sebagai {namaKarakter} ({finalRace} {finalClass})!";
            return RedirectToAction(nameof(Index));
        }

        // PLAYER MEMBATALKAN SESI / BOOKING (Maksimal H-1)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BatalkanBooking(int bookingId)
        {
            if (!SudahLogin()) return RedirectToAction("Login", "Account");

            var booking = _context.SessionBookings
                .Include(b => b.GameSession)
                .FirstOrDefault(b => b.Id == bookingId);

            if (booking == null) return NotFound();

            string currentUser = CurrentUsername();
            if (!IsAdmin() && booking.Pemesan != currentUser)
            {
                TempData["PesanError"] = "Anda tidak berhak membatalkan tiket milik pemain lain.";
                return RedirectToAction(nameof(Index));
            }

            TimeSpan selisihWaktu = booking.TanggalJadwal - DateTime.Now;
            if (selisihWaktu.TotalHours < 24)
            {
                TempData["PesanError"] = "Pembatalan ditolak! Sesi hanya dapat dibatalkan maksimal H-1 (24 jam sebelum jadwal dimulai).";
                return RedirectToAction(nameof(Index));
            }

            if (booking.GameSession != null && booking.GameSession.SlotTerisi > 0)
            {
                booking.GameSession.SlotTerisi -= 1;
            }

            string infoSesi = booking.Keterangan;
            _context.SessionBookings.Remove(booking);
            _context.SaveChanges();

            TempData["PesanSukses"] = $"Pendaftaran untuk '{infoSesi}' berhasil dibatalkan. Kuota kursi telah diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        // BOOKING PRIVATE DM
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SewaDM(int dmId, DateTime tanggalMain, string sistemPilihan, string catatanGrup)
        {
            if (!SudahLogin())
            {
                TempData["PesanError"] = "Silakan login terlebih dahulu untuk menyewa Dungeon Master!";
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Session") });
            }

            var dm = _context.DungeonMasters.FirstOrDefault(d => d.Id == dmId);
            if (dm == null) return NotFound();

            if (tanggalMain < DateTime.Now)
            {
                TempData["PesanError"] = "Tanggal jadwal bermain tidak boleh di masa lalu!";
                return RedirectToAction(nameof(Index));
            }

            string pemesan = CurrentUsername();

            _context.SessionBookings.Add(new SessionBooking
            {
                Pemesan = pemesan,
                TipeBooking = "Private DM",
                Keterangan = $"Sewa {dm.NamaDM} • Sistem: {sistemPilihan}" +
                             (string.IsNullOrWhiteSpace(catatanGrup) ? "" : $" ({catatanGrup.Trim()})"),
                TanggalJadwal = tanggalMain,
                TotalBiaya = dm.TarifPerSesi,
                Status = "Menunggu Konfirmasi DM"
            });

            _context.SaveChanges();
            TempData["PesanSukses"] = $"Permintaan sewa {dm.NamaDM} untuk tanggal {tanggalMain:dd MMM yyyy HH:mm} berhasil dikirim!";
            return RedirectToAction(nameof(Index));
        }

        // EDIT PROFIL & PORTOFOLIO DM
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfilDM(int id, string spesialisasiSistem, string gayaBermain,
            string pengalaman, decimal tarifPerSesi, string bio, IFormFile? fotoFile)
        {
            var dm = _context.DungeonMasters.FirstOrDefault(d => d.Id == id);
            if (dm == null) return NotFound();

            if (!PunyaAksesEditDM(dm))
            {
                TempData["PesanError"] = "Akses ditolak! Anda hanya dapat mengedit portofolio DM milik Anda sendiri.";
                return RedirectToAction(nameof(Index));
            }

            if (fotoFile != null && fotoFile.Length > 0)
            {
                string folderImages = Path.Combine(_env.WebRootPath, "images");
                if (!Directory.Exists(folderImages)) Directory.CreateDirectory(folderImages);

                string namaFileUnik = $"dm_{Guid.NewGuid():N}_{Path.GetFileName(fotoFile.FileName)}";
                string pathLengkap = Path.Combine(folderImages, namaFileUnik);

                using (var stream = new FileStream(pathLengkap, FileMode.Create))
                {
                    await fotoFile.CopyToAsync(stream);
                }
                dm.FotoUrl = namaFileUnik;
            }

            dm.SpesialisasiSistem = spesialisasiSistem;
            dm.GayaBermain = gayaBermain;
            dm.Pengalaman = pengalaman;
            dm.TarifPerSesi = tarifPerSesi;
            dm.Bio = bio;

            _context.SaveChanges();
            TempData["PesanSukses"] = $"Profil & portofolio {dm.NamaDM} berhasil diperbarui!";
            return RedirectToAction(nameof(Index));
        }

        // BUAT SESI OPEN TABLE BARU
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BuatSesiBaru(string judulSesi, string sistemGame, string levelKarakter,
            DateTime jadwalMain, int kuotaMaksimal, decimal biayaPerPemain, int dungeonMasterId, string deskripsiSingkat)
        {
            if (!BisaKelolaSesi())
            {
                TempData["PesanError"] = "Akses ditolak! Hanya Dungeon Master atau Admin yang dapat membuka sesi baru.";
                return RedirectToAction("Login", "Account");
            }

            if (IsDM())
            {
                var dmProfil = _context.DungeonMasters.FirstOrDefault(d => d.NamaDM.ToLower() == CurrentUsername().ToLower());
                if (dmProfil != null) dungeonMasterId = dmProfil.Id;
            }

            _context.GameSessions.Add(new GameSession
            {
                JudulSesi = judulSesi,
                SistemGame = sistemGame,
                LevelKarakter = levelKarakter,
                JadwalMain = jadwalMain,
                KuotaMaksimal = Math.Max(2, kuotaMaksimal),
                SlotTerisi = 0,
                BiayaPerPemain = biayaPerPemain,
                DungeonMasterId = dungeonMasterId,
                DeskripsiSingkat = deskripsiSingkat
            });

            _context.SaveChanges();
            TempData["PesanSukses"] = $"Sesi Open Table '{judulSesi}' berhasil dipublikasikan!";
            return RedirectToAction(nameof(Index));
        }

        // EDIT SESI
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditSesi(int id, string judulSesi, string sistemGame, string levelKarakter,
            DateTime jadwalMain, int kuotaMaksimal, decimal biayaPerPemain, string deskripsiSingkat)
        {
            var sesi = _context.GameSessions
                .Include(s => s.DungeonMaster)
                .Include(s => s.Bookings)
                .FirstOrDefault(s => s.Id == id);

            if (sesi == null) return NotFound();

            if (!PunyaAksesEditSesi(sesi))
            {
                TempData["PesanError"] = "Akses ditolak! Anda hanya dapat mengedit jadwal sesi milik Anda sendiri.";
                return RedirectToAction(nameof(Index));
            }

            sesi.JudulSesi = judulSesi;
            sesi.SistemGame = sistemGame;
            sesi.LevelKarakter = levelKarakter;
            sesi.JadwalMain = jadwalMain;
            sesi.KuotaMaksimal = Math.Max(sesi.JumlahTerisiAktual, kuotaMaksimal);
            sesi.BiayaPerPemain = biayaPerPemain;
            sesi.DeskripsiSingkat = deskripsiSingkat;

            _context.SaveChanges();
            TempData["PesanSukses"] = $"Detail sesi '{sesi.JudulSesi}' berhasil diperbarui!";
            return RedirectToAction(nameof(Index));
        }

        // KELUARKAN PEMAIN DARI MEJA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KeluarkanPemain(int bookingId, int sessionId)
        {
            var sesi = _context.GameSessions
                .Include(s => s.DungeonMaster)
                .Include(s => s.Bookings)
                .FirstOrDefault(s => s.Id == sessionId);

            if (sesi == null) return NotFound();

            if (!PunyaAksesEditSesi(sesi))
            {
                TempData["PesanError"] = "Akses ditolak! Anda bukan DM pemilik meja ini.";
                return RedirectToAction(nameof(Index));
            }

            var booking = _context.SessionBookings.FirstOrDefault(b => b.Id == bookingId && b.GameSessionId == sessionId);
            if (booking != null)
            {
                _context.SessionBookings.Remove(booking);
                sesi.SlotTerisi = Math.Max(0, sesi.Bookings.Count - 1);
                _context.SaveChanges();
                TempData["PesanSukses"] = $"Pemain '{booking.Pemesan}' telah dikeluarkan dari meja. Kuota kursi kembali +1.";
            }

            return RedirectToAction(nameof(Index));
        }

        // HAPUS SESI
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult HapusSesi(int id)
        {
            var sesi = _context.GameSessions
                .Include(s => s.DungeonMaster)
                .Include(s => s.Bookings)
                .FirstOrDefault(s => s.Id == id);

            if (sesi == null) return NotFound();

            if (!PunyaAksesEditSesi(sesi))
            {
                TempData["PesanError"] = "Akses ditolak! Anda hanya dapat menghapus sesi milik Anda sendiri.";
                return RedirectToAction(nameof(Index));
            }

            _context.SessionBookings.RemoveRange(sesi.Bookings);
            _context.GameSessions.Remove(sesi);
            _context.SaveChanges();

            TempData["PesanSukses"] = $"Sesi '{sesi.JudulSesi}' telah dibatalkan dan dihapus.";
            return RedirectToAction(nameof(Index));
        }
    }
}