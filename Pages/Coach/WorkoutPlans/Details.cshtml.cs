using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EdzoSeged.Data;
using EdzoSeged.Models;

namespace EdzoSeged.Pages.Coach.WorkoutPlans
{
    public class DetailsModel : PageModel
    {
        // ================================
        // ADATBÁZIS-KONTEXTUS
        // ================================
        private readonly ApplicationDbContext _context;

        // Konstruktor – Dependency Injection
        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================================
        // MEGJELENÍTENDŐ EDZÉSTERV
        // ================================
        public WorkoutPlan WorkoutPlan { get; set; }

        // ================================
        // GET – EDZÉSTERV RÉSZLETEINEK BETÖLTÉSE
        // ================================
        public async Task<IActionResult> OnGetAsync(int id)
        {
            // Edzésterv lekérése az adatbázisból
            // Kapcsolódó gyakorlatokkal és edzővel együtt
            WorkoutPlan = await _context.WorkoutPlans
                .Include(w => w.Exercises)
                .Include(w => w.Coach)
                .FirstOrDefaultAsync(w => w.Id == id);

            // Ha nem létezik ilyen edzésterv
            if (WorkoutPlan == null)
            {
                return NotFound();
            }

            // Oldal megjelenítése
            return Page();
        }
    }
}
