using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EdzoSeged.Data;
using EdzoSeged.Models;

namespace EdzoSeged.Pages.Coach.WorkoutPlans
{
    // ===========================================================
    // EDZÉSTERV SZERKESZTÉSE – PAGE MODEL
    // ===========================================================
    public class EditModel : PageModel
    {
        // Adatbázis kontextus (Dependency Injection)
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // -----------------------------------------------------------
        // Az éppen szerkesztett edzésterv (űrlaphoz kötve)
        // -----------------------------------------------------------
        [BindProperty]
        public WorkoutPlan WorkoutPlan { get; set; }

        // -----------------------------------------------------------
        // Gyakorlatok szöveges listája (vesszővel elválasztva)
        // A View-ban egy input mezőhöz van kötve
        // -----------------------------------------------------------
        [BindProperty]
        public string ExercisesList { get; set; }

        // ===========================================================
        // GET – Szerkesztő oldal betöltése
        // ===========================================================
        public async Task<IActionResult> OnGetAsync(int id)
        {
            // Edzésterv betöltése a hozzá tartozó gyakorlatokkal
            WorkoutPlan = await _context.WorkoutPlans
                .Include(w => w.Exercises)
                .AsNoTracking() // Csak olvasás, nem követjük az állapotot
                .FirstOrDefaultAsync(w => w.Id == id);

            // Ha nincs ilyen edzésterv
            if (WorkoutPlan == null)
                return NotFound();

            // -------------------------------------------------------
            // Gyakorlatok átalakítása szöveges formába
            // (pl.: "fekvőtámasz, guggolás, plank")
            // -------------------------------------------------------
            ExercisesList = string.Join(", ",
                WorkoutPlan.Exercises.Select(e => e.Name));

            return Page();
        }

        // ===========================================================
        // POST – Edzésterv módosítás mentése
        // ===========================================================
        public IActionResult OnPost()
        {
            // A meglévő edzésterv betöltése a gyakorlatokkal együtt
            var existing = _context.WorkoutPlans
                .Include(w => w.Exercises)
                .FirstOrDefault(w => w.Id == WorkoutPlan.Id);

            // Ha nem található
            if (existing == null)
                return NotFound();

            // -------------------------------------------------------
            // Alap adatok frissítése
            // -------------------------------------------------------
            existing.Name = WorkoutPlan.Name;
            existing.BurnedCalories = WorkoutPlan.BurnedCalories;
            existing.DurationMinutes = WorkoutPlan.DurationMinutes;
            existing.Difficulty = WorkoutPlan.Difficulty;

            // -------------------------------------------------------
            // Régi gyakorlatok törlése
            // -------------------------------------------------------
            _context.Exercises.RemoveRange(existing.Exercises);

            // -------------------------------------------------------
            // Új gyakorlatlista létrehozása
            // -------------------------------------------------------
            existing.Exercises = new List<Exercise>();

            if (!string.IsNullOrWhiteSpace(ExercisesList))
            {
                // A bevitt szöveg feldarabolása vesszők mentén
                var items = ExercisesList
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim());

                foreach (var name in items)
                {
                    existing.Exercises.Add(new Exercise
                    {
                        Name = name,
                        WorkoutPlanId = existing.Id
                    });
                }
            }

            // -------------------------------------------------------
            // Változások mentése az adatbázisba
            // -------------------------------------------------------
            _context.SaveChanges();

            // Visszairányítás az edzéstervek listájára
            return RedirectToPage("Index");
        }
    }
}
