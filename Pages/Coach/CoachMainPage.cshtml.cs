using EdzoSeged.Data;
using EdzoSeged.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EdzoSeged.Pages.Coach
{
    // ===========================================================
    // EDZŐI KEZDŐOLDAL 
    // ===========================================================
    // Ez az oldal felel:
    //  - a bejelentkezett edző adatainak betöltéséért
    //  - a feliratkozott felhasználók megjelenítéséért
    //  - szűrésért (nem, életkor)
    //  - statisztikák (diagram) adatainak előállításáért
    // ===========================================================
    public class CoachMainPageModel : PageModel
    {
        // -----------------------------------------------------------
        // ADATBÁZIS KAPCSOLAT (Dependency Injection)
        // -----------------------------------------------------------
        private readonly ApplicationDbContext _context;

        public CoachMainPageModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // -----------------------------------------------------------
        // BEJELENTKEZETT EDZŐ ADATAI 
        // -----------------------------------------------------------
        // UserId: az edző azonosítója az adatbázisban
        // Username: megjelenítéshez használt név
        public int UserId { get; set; }
        public string Username { get; set; } = "";

        // -----------------------------------------------------------
        // SZŰRÉSI PARAMÉTEREK 
        // -----------------------------------------------------------
        // Ezek határozzák meg, mely felhasználók jelenjenek meg
        public string? Gender { get; set; }
        public int? MinAge { get; set; }
        public int? MaxAge { get; set; }

        // -----------------------------------------------------------
        // MEGJELENÍTÉSHEZ SZÜKSÉGES ADATOK
        // -----------------------------------------------------------
        // Az edzőhöz tartozó felhasználók
        public List<AppUser> Subscribers { get; set; } = new();

        // Diagramhoz szükséges adatok
        public List<string> PlanNames { get; set; } = new();
        public List<int> PlanCounts { get; set; } = new();

        // -----------------------------------------------------------
        // GET – EDZŐI KEZDŐOLDAL BETÖLTÉSE
        // -----------------------------------------------------------
        public async Task<IActionResult> OnGetAsync(string? gender, int? minAge, int? maxAge)
        {

            if (!Request.Cookies.TryGetValue("UserId", out var userIdStr)
                || !int.TryParse(userIdStr, out var userId))
            {
                return RedirectToPage("/Index");
            }

            // Bejelentkezett edző adatainak eltárolása
            UserId = userId;
            Username = Request.Cookies["Username"] ?? "";

            // -------------------------------------------------------
            // SZŰRŐK VISSZATÖLTÉSE A NÉZET SZÁMÁRA
            // -------------------------------------------------------
            Gender = gender;
            MinAge = minAge;
            MaxAge = maxAge;

            // -------------------------------------------------------
            // FELHASZNÁLÓK LEKÉRDEZÉSE AZ ADATBÁZISBÓL
            // -------------------------------------------------------
            // Csak azok a felhasználók jelennek meg:
            //  - akiknek van kiválasztott edzésterve
            //  - és az edzésterv a bejelentkezett edzőhöz tartozik
            var query = _context.Users
                .Include(u => u.UserWorkoutSelections)
                    .ThenInclude(sel => sel.WorkoutPlan)
                .Where(u =>
                    u.UserWorkoutSelections.Any(sel =>
                        sel.WorkoutPlan != null &&
                        sel.WorkoutPlan.CoachId == UserId
                    ))
                .AsQueryable();

            // -------------------------------------------------------
            // NEM SZERINTI SZŰRÉS 
            // -------------------------------------------------------
            if (!string.IsNullOrEmpty(gender))
                query = query.Where(u => u.Gender == gender);

            // -------------------------------------------------------
            // MINIMUM ÉLETKOR SZŰRÉS
            // -------------------------------------------------------
            if (minAge.HasValue)
                query = query.Where(u => u.Age >= minAge.Value);

            // -------------------------------------------------------
            // MAXIMUM ÉLETKOR SZŰRÉS
            // -------------------------------------------------------
            if (maxAge.HasValue)
                query = query.Where(u => u.Age <= maxAge.Value);

            // -------------------------------------------------------
            // FELHASZNÁLÓK BETÖLTÉSE A MEMÓRIÁBA
            // -------------------------------------------------------
            Subscribers = await query.ToListAsync();

            // -------------------------------------------------------
            // DIAGRAM ADATOK ELŐKÉSZÍTÉSE
            // -------------------------------------------------------
            // Csak az edző saját edzéstervei jelennek meg
            PlanNames = await _context.WorkoutPlans
                .Where(p => p.CoachId == UserId)
                .Select(p => p.Name)
                .ToListAsync();

            // Megszámoljuk, hány felhasználó választotta az egyes terveket
            PlanCounts = await _context.WorkoutPlans
          .Where(p => p.CoachId == UserId)
          .Select(p =>
              p.UserWorkoutSelections.Count(sel => sel.WorkoutPlan != null)
          )
          .ToListAsync();


            // Oldal megjelenítése
            return Page();
        }

        // -----------------------------------------------------------
        // POST – VISSZANAVIGÁLÁS A DASHBOARDRA
        // -----------------------------------------------------------
        public IActionResult OnPostGoToDashboard()
        {
            return RedirectToPage("/Coach/CoachMainPage");
        }
    }
}
