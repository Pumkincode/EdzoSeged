using EdzoSeged.Data;
using EdzoSeged.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Linq;

namespace EdzoSeged.Pages.Coach.WorkoutPlans
{
    // ============================================================
    // CREATE MODEL – ÚJ EDZÉSTERV LÉTREHOZÁSA (EDZŐI OLDAL)
    // ============================================================
    // Ez a PageModel felelős az új edzéstervek adatbázisba mentéséért.
    //
    // Az oldal kizárólag edzők számára elérhető, az edző azonosítása
    // cookie segítségével történik.
    //
    // A hozzá tartozó Razor Page: Create.cshtml
    // ============================================================
    public class CreateModel : PageModel
    {
        // ------------------------------------------------------------
        // Adatbázis context (Entity Framework Core)
        // ------------------------------------------------------------
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------
        // Az edzésterv modellje
        // A Razor Page űrlap mezői ehhez kötődnek (asp-for)
        // ------------------------------------------------------------
        [BindProperty]
        public WorkoutPlan WorkoutPlan { get; set; }

        // ------------------------------------------------------------
        // Gyakorlatok szöveges formában (vesszővel elválasztva)
        // pl.: "fekvőtámasz, guggolás, plank"
        // ------------------------------------------------------------
        [BindProperty]
        public string ExercisesInput { get; set; } = "";

        // ------------------------------------------------------------
        // POST – Új edzésterv mentése
        // ------------------------------------------------------------
        public IActionResult OnPost()
        {
            // Modell validáció ellenőrzése
            // Ha bármely mező érvénytelen, az oldal újratölt
            if (!ModelState.IsValid)
                return Page();

            // --------------------------------------------------------
            // Jogosultság ellenőrzése
            // Ha nincs UserId cookie, akkor nincs bejelentkezett edző
            // --------------------------------------------------------
            if (!Request.Cookies.ContainsKey("UserId"))
                return RedirectToPage("/Index");

            // --------------------------------------------------------
            // Edző azonosítása cookie alapján
            // --------------------------------------------------------
            int coachId = int.Parse(Request.Cookies["UserId"]);

            // Az edzéstervhez hozzárendeljük az edző ID-ját
            WorkoutPlan.CoachId = coachId;

            // --------------------------------------------------------
            // GYAKORLATOK FELDOLGOZÁSA
            // --------------------------------------------------------
            // A felhasználó által megadott szöveget 
            // vesszők mentén, majd Exercise objektumokká alakítjuk
            WorkoutPlan.Exercises = ExercisesInput
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => new Exercise
                {
                    Name = x.Trim()
                })
                .ToList();

            // --------------------------------------------------------
            // EDZÉSTERV MENTÉSE AZ ADATBÁZISBA
            // --------------------------------------------------------
            _context.WorkoutPlans.Add(WorkoutPlan);
            _context.SaveChanges();

            // Sikeres mentés után visszairányítás az edzéstervek listájára
            return RedirectToPage("Index");
        }
    }
}
