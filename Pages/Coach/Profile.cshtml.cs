using EdzoSeged.Data;
using EdzoSeged.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Xml.Serialization;

namespace EdzoSeged.Pages.Coach
{
    // ============================================================
    // PROFILEMODEL
    // ------------------------------------------------------------
    // EZ AZ OSZTÁLY FELELÕS:
    // - egy kiválasztott felhasználó adatainak betöltéséért
    // - a profil oldal megjelenítéséért
    // - a fejlõdési adatok (súly) lekéréséért
    // - a felhasználói adatok XML exportjáért
    // ============================================================
    public class ProfileModel : PageModel
    {
        // ------------------------------------------------------------
        // ADATBÁZIS KAPCSOLAT
        // ------------------------------------------------------------
        private readonly ApplicationDbContext _context;

        // Dependency Injection:
        // az ApplicationDbContext automatikusan átadásra kerül
        public ProfileModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // AZ OLDALON HASZNÁLT ADATOK
        // ============================================================

        // A megjelenített felhasználó adatai
        public AppUser User { get; set; }

        // A felhasználó legutóbb rögzített magassága (cm)
        public double? Height { get; set; }

        // A felhasználó fejlõdési (súly) adatai
        // Diagram megjelenítéshez használjuk
        public List<ProgressRecord> Weights { get; set; } = new();

        // ============================================================
        // GET KÉRÉS – PROFIL OLDAL BETÖLTÉSE
        // ============================================================
        public async Task<IActionResult> OnGetAsync(int userId)
        {
            // --------------------------------------------------------
            // FELHASZNÁLÓ BETÖLTÉSE
            // --------------------------------------------------------
            // Az URL-ben kapott userId alapján keresünk
            User = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            // Ha a felhasználó nem létezik
            
            if (User == null)
                return NotFound();

            // --------------------------------------------------------
            // MAGASSÁG LEKÉRÉSE
            // --------------------------------------------------------
            // A felhasználóhoz tartozó legfrissebb magasságadat
            Height = await _context.UserHeights
                .Where(h => h.UserId == userId)
                .OrderByDescending(h => h.Id)
                .Select(h => h.HeightCm)
                .FirstOrDefaultAsync();

            // --------------------------------------------------------
            // SÚLY / FEJLÕDÉSI ADATOK LEKÉRÉSE
            // --------------------------------------------------------
            // Idõrendi sorrendben, grafikonhoz
            Weights = await _context.ProgressRecords
                .Where(p => p.UserId == userId)
                .OrderBy(p => p.Date)
                .ToListAsync();

            // Az oldal megjelenítése
            return Page();
        }

        // ============================================================
        // POST KÉRÉS – PROFIL EXPORTÁLÁSA XML FORMÁTUMBAN
        // ============================================================
        public IActionResult OnPostExportXml(int id)
        {
            // --------------------------------------------------------
            // FELHASZNÁLÓ ELLENÕRZÉSE
            // --------------------------------------------------------
            var user = _context.Users.FirstOrDefault(u => u.Id == id);

            // Ha nincs ilyen felhasználó  
            if (user == null)
                return NotFound();

            // --------------------------------------------------------
            // FEJLÕDÉSI ADATOK (SÚLY + REKORD) ÖSSZEGYÛJTÉSE
            // --------------------------------------------------------
            // Csak a szükséges mezõk kerülnek exportálásra (DTO)
            var weights = _context.ProgressRecords
                .Where(p => p.UserId == id)
                .OrderBy(p => p.Date)
                .Select(p => new RekordDto
                {
                    Date = p.Date,
                    WeightKg = p.WeightKg,
                    PersonalRecord = p.PersonalRecord
                })
                .ToList();

            // --------------------------------------------------------
            // MAGASSÁG LEKÉRÉSE
            // --------------------------------------------------------
            var userHeight = _context.UserHeights
                .Where(h => h.UserId == id)
                .OrderByDescending(h => h.Id)
                .FirstOrDefault();

            // --------------------------------------------------------
            // XML-BE EXPORTÁLHATÓ OBJEKTUM ÖSSZEÁLLÍTÁSA
            // --------------------------------------------------------
            var exportUser = new UserExportDto
            {
                Id = user.Id,
                Username = user.Username,
                Height = userHeight?.HeightCm ?? 0,
                Weights = weights
            };

            // --------------------------------------------------------
            // XML SOROSÍTÁS (SERIALIZATION)
            // --------------------------------------------------------
            var serializer = new XmlSerializer(typeof(UserExportDto));
            byte[] xmlBytes;

            // XML memóriába mentése
            using (var memoryStream = new MemoryStream())
            {
                serializer.Serialize(memoryStream, exportUser);
                xmlBytes = memoryStream.ToArray();
            }

            // --------------------------------------------------------
            // XML FÁJL LETÖLTÉSKÉNT TÖRTÉNÕ VISSZAADÁSA
            // --------------------------------------------------------
            return File(
                xmlBytes,
                "application/xml",
                $"user_{id}.xml"
            );
        }

        // ============================================================
        // DTO OSZTÁLYOK – XML EXPORTHOZ
        // ============================================================

        // Felhasználó export modell
        // Csak a szükséges adatokat tartalmazza
        public class UserExportDto
        {
            public int Id { get; set; }
            public string Username { get; set; }
            public double Height { get; set; }
            public List<RekordDto> Weights { get; set; }
        }

        // Egy fejlõdési rekord export modellje
        public class RekordDto
        {
            public DateTime Date { get; set; }
            public double WeightKg { get; set; }
            public int? PersonalRecord { get; set; }
        }
    }
}
