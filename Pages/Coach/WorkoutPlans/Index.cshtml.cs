using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EdzoSeged.Data;
using EdzoSeged.Models;

namespace EdzoSeged.Pages.Coach.WorkoutPlans
{
    // -----------------------------------------------------------
    // EDZÉSTERVEK LISTÁZÁSA – COACH OLDAL
    // -----------------------------------------------------------
    public class IndexModel : PageModel
    {
        // Adatbázis kapcsolat (Dependency Injection)
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // -----------------------------------------------------------
        // AZ OLDALON MEGJELENÍTETT EDZÉSTERVEK
        // -----------------------------------------------------------
        public IList<WorkoutPlan> WorkoutPlans { get; set; }

        // -----------------------------------------------------------
        // KERESÉSI KIFEJEZÉS (GET paraméterként is működik)
        // -----------------------------------------------------------
        // SupportsGet = true → URL-ből is megkapja az értéket
        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; } = "";

        // -----------------------------------------------------------
        // GET – EDZÉSTERVEK BETÖLTÉSE
        // -----------------------------------------------------------
        public IActionResult OnGet()
        {
            // -------------------------------------------------------
            // BEJELENTKEZÉS ELLENŐRZÉSE
            // -------------------------------------------------------
            // Ha nincs UserId cookie → visszairányítás a login oldalra
            if (!Request.Cookies.ContainsKey("UserId"))
                return RedirectToPage("/Index");

            // Bejelentkezett edző azonosítója cookie-ból
            int coachId = int.Parse(Request.Cookies["UserId"]);

            // -------------------------------------------------------
            // ALAP ADATBÁZIS LEKÉRDEZÉS
            // -------------------------------------------------------
            // Csak az adott edző edzéstervei
            // + Gyakorlatok betöltése (Include)
            var query = _context.WorkoutPlans
                .Include(w => w.Exercises)
                .Where(w => w.CoachId == coachId)
                .AsQueryable();

            // -------------------------------------------------------
            // KERESÉS NÉV ALAPJÁN (ha van keresőkifejezés)
            // -------------------------------------------------------
            if (!string.IsNullOrEmpty(SearchTerm))
            {
                query = query.Where(w => w.Name.Contains(SearchTerm));
            }

            // -------------------------------------------------------
            // LEKÉRDEZÉS FUTTATÁSA ÉS EREDMÉNY TÁROLÁSA
            // -------------------------------------------------------
            WorkoutPlans = query.ToList();

            // Oldal megjelenítése
            return Page();
        }
    }
}
