using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EdzoSeged.Data;
using EdzoSeged.Models;

namespace EdzoSeged.Pages.Coach.WorkoutPlans
{
    // =====================================================
    // EDZÉSTERV TÖRLÉSÉT KEZELŐ PAGE MODEL
    // =====================================================
    public class DeleteModel : PageModel
    {
        // =================================================
        // ADATBÁZIS KONTEXTUS
        // =================================================
        private readonly ApplicationDbContext _context;

        // Konstruktor – Dependency Injection segítségével
        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // =================================================
        // TÖRÖLNI KÍVÁNT EDZÉSTERV
        // =================================================
        // BindProperty: a Razor oldal és a PageModel között
        // automatikusan átadja az adatokat (POST esetén is)
        [BindProperty]
        public WorkoutPlan WorkoutPlan { get; set; }

        // =================================================
        // GET METÓDUS
        // =================================================
        // Feladata:
        // - a törlési megerősítő oldal megjelenítése
        // - az edzésterv adatainak betöltése az adatbázisból

        // Edzésterv betöltése az edző adataival együtt
        public async Task<IActionResult> OnGetAsync(int id)
        {
            WorkoutPlan = await _context.WorkoutPlans
                .Include(w => w.Coach)
                .Include(w => w.Exercises) 
                .FirstOrDefaultAsync(m => m.Id == id);

            if (WorkoutPlan == null)
            {
                return NotFound();
            }

            return Page();
        }



        // =================================================
        // POST METÓDUS
        // =================================================
        // Feladata:
        // - a tényleges törlés végrehajtása
        // - majd visszairányítás az edzéstervek listájára
        public async Task<IActionResult> OnPostAsync()
        {
            // Edzésterv újbóli betöltése az adatbázisból
            // (biztonságosabb, mint a kliens által küldött adat)
            var plan = await _context.WorkoutPlans
                .FindAsync(WorkoutPlan.Id);

            // Ha az edzésterv időközben törölve lett
            if (plan == null)
            {
                return NotFound();
            }

            // Edzésterv törlése
            _context.WorkoutPlans.Remove(plan);

            // Változások mentése az adatbázisba
            await _context.SaveChangesAsync();

            // Visszairányítás az edzéstervek listájára
            return RedirectToPage("./Index");
        }
    }
}
