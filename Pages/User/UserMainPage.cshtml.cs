using EdzoSeged.Data;
using EdzoSeged.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace EdzoSeged.Pages.User
{
    // ============================================================
    // FELHASZNÁLÓI FŐOLDAL BACKEND (PageModel)
 
    public class UserMainPageModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        // Adatbázis kontextus injektálása
        public UserMainPageModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // VIEW-MODEL ADATOK
        // ------------------------------------------------------------
        // Ezeket az adatokat használja a Razor oldal megjelenítéshez
        // ============================================================

        // Bejelentkezett felhasználó
        public AppUser LoggedInUser { get; set; } = default!;

        // Összes elérhető edző
        public List<AppUser> Coaches { get; set; } = new();

        // A kiválasztott edző (ha van)
        public AppUser? SelectedCoach { get; set; }

        // Edzéstervek listája
        public List<WorkoutPlan> WorkoutPlans { get; set; } = new();

        // Fejlődési adatok (táblázathoz + grafikonhoz)
        public List<ProgressRecord> ProgressData { get; set; } = new();

        // Felhasználó magassága
        public UserHeight? UserHeight { get; set; }

        // JSON formátumú adat a Chart.js grafikonhoz
        public string ChartDataJson { get; set; } = "[]";


        public async Task<IActionResult> OnGetAsync(string? username)
        {
            // Ha nincs felhasználónév → hiba
            if (string.IsNullOrWhiteSpace(username))
                return RedirectToPage("/Error");

            // Felhasználó betöltése
            LoggedInUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (LoggedInUser == null)
                return RedirectToPage("/Error");

            // Edzők betöltése (Role == "Edző")
            Coaches = await _context.Users
                .Where(u => u.Role == "Edző")
                .ToListAsync();

            // Ha van kiválasztott edző
            if (LoggedInUser.CoachId.HasValue)
            {
                SelectedCoach = await _context.Users
                    .Include(c => c.WorkoutPlans)
                    .FirstOrDefaultAsync(c => c.Id == LoggedInUser.CoachId);

                if (SelectedCoach != null)
                    WorkoutPlans = SelectedCoach.WorkoutPlans.ToList();
            }

            // Felhasználó edzésterv-választásai
            var userPlans = await _context.UserWorkoutSelections
                .Include(s => s.WorkoutPlan)
                    .ThenInclude(p => p.Exercises)
                .Where(s => s.UserId == LoggedInUser.Id)
                .ToListAsync();

            // Ha van kiválasztott edzésterv
            if (userPlans.Any())
            {
                WorkoutPlans = userPlans
                    .Select(p => p.WorkoutPlan)
                    .ToList();
            }

            // Fejlődési adatok betöltése
            ProgressData = await _context.ProgressRecords
                .Where(p => p.UserId == LoggedInUser.Id)
                .OrderBy(p => p.Date)
                .ToListAsync();

            // Magasság betöltése
            UserHeight = await _context.UserHeights
                .FirstOrDefaultAsync(h => h.UserId == LoggedInUser.Id);

            // Grafikonhoz JSON előállítása
            ChartDataJson = System.Text.Json.JsonSerializer.Serialize(
                ProgressData.Select(p => new
                {
                    date = p.Date.ToString("yyyy-MM-dd"),
                    record = p.PersonalRecord
                })
            );

            return Page();
        }


        // ============================================================
        // POST – EDZŐ KIVÁLASZTÁSA
        // ------------------------------------------------------------
        // A felhasználóhoz hozzárendelünk egy edzőt
        // ============================================================
        public async Task<IActionResult> OnPostSelectCoachAsync(int CoachId, string username)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return RedirectToPage("/Error");

            // Ha már van edző, nem engedjük újra választani
            if (user.CoachId.HasValue)
                return RedirectToPage(new { username });

            user.CoachId = CoachId;
            await _context.SaveChangesAsync();

            return RedirectToPage(new { username });
        }


        // ============================================================
        // POST – EDZÉSTERV KIVÁLASZTÁSA
        // ------------------------------------------------------------
        // Kapcsolótábla (UserWorkoutSelections) bővítése
        // ============================================================
        public async Task<IActionResult> OnPostSelectPlanAsync(int WorkoutPlanId, string username)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return RedirectToPage("/Error");

            // Ellenőrzés: már ki van-e választva
            var existing = await _context.UserWorkoutSelections
                .FirstOrDefaultAsync(s =>
                    s.UserId == user.Id &&
                    s.WorkoutPlanId == WorkoutPlanId);

            if (existing == null)
            {
                _context.UserWorkoutSelections.Add(new UserWorkoutSelection
                {
                    UserId = user.Id,
                    WorkoutPlanId = WorkoutPlanId
                });

                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { username });
        }


        // ============================================================
        // POST – MAGASSÁG MEGADÁSA
        // ------------------------------------------------------------
        // Csak akkor mentjük, ha még nem létezik
        // ============================================================
        public async Task<IActionResult> OnPostSetHeightAsync(string username, double Height)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return RedirectToPage("/Error");

            var existing = await _context.UserHeights
                .FirstOrDefaultAsync(h => h.UserId == user.Id);

            if (existing == null)
            {
                _context.UserHeights.Add(new UserHeight
                {
                    UserId = user.Id,
                    HeightCm = Height
                });

                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { username });
        }


        // ============================================================
        // POST – FEJLŐDÉSI ADAT FELVITELE
        // ------------------------------------------------------------
        // Új ProgressRecord rekord mentése
        // ============================================================
        public async Task<IActionResult> OnPostAddProgressAsync(
            string username,
            double Weight,
            int Calories,
            int PersonalRecord)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return RedirectToPage("/Error");

            _context.ProgressRecords.Add(new ProgressRecord
            {
                UserId = user.Id,
                Date = DateTime.Now,
                WeightKg = Weight,
                DailyCalories = Calories,
                PersonalRecord = PersonalRecord
            });

            await _context.SaveChangesAsync();

            return RedirectToPage(new { username });
        }


        // ============================================================
        // POST – XML EXPORT
        // ------------------------------------------------------------
        // A felhasználó fejlődési adataiból XML fájl készül
        // ============================================================
        public async Task<IActionResult> OnPostExportXmlAsync(string username)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return RedirectToPage("/Error");

            var records = await _context.ProgressRecords
                .Where(p => p.UserId == user.Id)
                .ToListAsync();

            // XML struktúra létrehozása LINQ to XML segítségével
            var xml = new XElement("ProgressRecords",
                records.Select(r =>
                    new XElement("Record",
                        new XAttribute("Date", r.Date.ToShortDateString()),
                        new XElement("WeightKg", r.WeightKg),
                        new XElement("DailyCalories", r.DailyCalories),
                        new XElement("PersonalRecord", r.PersonalRecord)
                    )
                ));

            // XML fájl visszaadása letöltésként
            var fileBytes = System.Text.Encoding.UTF8.GetBytes(xml.ToString());
            return File(fileBytes, "application/xml", "progress.xml");
        }
    }
}
