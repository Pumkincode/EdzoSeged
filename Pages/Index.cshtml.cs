using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EdzoSeged.Data;
using System.Linq;
using BCrypt.Net;

namespace EdzoSeged.Pages
{
    // ============================================================
    // BEJELENTKEZÉSI OLDAL BACKEND (PageModel)
    // ------------------------------------------------------------
    // Ez az osztály kezeli:
    //  - a felhasználó bejelentkezését
    //  - a jelszó ellenõrzését (BCrypt)
    //  - a cookie-k létrehozását
    //  - a szerepkör alapú átirányítást
    // ============================================================
    public class IndexModel : PageModel
    {
        
        // ADATBÁZIS KAPCSOLAT
       
        private readonly ApplicationDbContext _context;

        // Konstruktor – dependency injection-nel megkapjuk a DbContext-et
        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // FORM ADATOK (BindProperty)
        // ------------------------------------------------------------
        // Ezek automatikusan összekapcsolódnak a Razor oldalon
        // található input mezõkkel
        // ============================================================

        [BindProperty]
        public string Username { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        // ============================================================
        // POST – BEJELENTKEZÉS KEZELÉSE
        // ------------------------------------------------------------
        // Akkor fut le, amikor a felhasználó elküldi a login formot
        // ============================================================
        public IActionResult OnPost()
        {
            // --------------------------------------------------------
            // 1. ALAP VALIDÁCIÓ – ÜRES MEZÕK ELLENÕRZÉSE
            // --------------------------------------------------------
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                // Hibát adunk vissza a Razor oldalnak
                ModelState.AddModelError(
                    "",
                    "Kérlek add meg a felhasználónevet és a jelszót!"
                );

                // Maradunk a bejelentkezési oldalon
                return Page();
            }

            // --------------------------------------------------------
            // 2. FELHASZNÁLÓ LEKÉRÉSE ADATBÁZISBÓL
            // --------------------------------------------------------
            // A felhasználónév alapján megkeressük a felhasználót
            var user = _context.Users
                .FirstOrDefault(u => u.Username == Username);

            if (user == null)
            {
                // Ha nincs ilyen felhasználó
                ModelState.AddModelError(
                    "",
                    "Hibás felhasználónév vagy jelszó!"
                );
                return Page();
            }

            // --------------------------------------------------------
            // 3. JELSZÓ ELLENÕRZÉSE (BCrypt)
            // --------------------------------------------------------
            // A megadott jelszót összehasonlítjuk
            // az adatbázisban tárolt hash-sel
            if (!BCrypt.Net.BCrypt.Verify(Password, user.PasswordHash))
            {
                ModelState.AddModelError(
                    "",
                    "Hibás jelszó!"
                );
                return Page();
            }

            // ========================================================
            // SIKERES BEJELENTKEZÉS
            // ========================================================

            // --------------------------------------------------------
            // 4. COOKIE-K BEÁLLÍTÁSA
            // --------------------------------------------------------
            // Ezek segítségével azonosítjuk a felhasználót
            // a további oldalak betöltésekor
            // --------------------------------------------------------

            // Felhasználó azonosító
            Response.Cookies.Append("UserId", user.Id.ToString(), new CookieOptions
            {
                HttpOnly = true,                 
                Expires = DateTime.UtcNow.AddMinutes(30)
            });

            // Felhasználó szerepkör
            Response.Cookies.Append("UserRole", user.Role, new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddMinutes(30)
            });

            // Felhasználónév
            Response.Cookies.Append("Username", user.Username, new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddMinutes(30)
            });

            // --------------------------------------------------------
            // 5. SZEREPKÖR ALAPÚ ÁTIRÁNYÍTÁS
            // --------------------------------------------------------
            if (user.Role == "Edzõ")
            {
                // Edzõ fõoldalra irányítás
                return RedirectToPage("/Coach/CoachMainPage");
            }
            else if (user.Role == "Felhasználó")
            {
                // Felhasználói fõoldalra irányítás
                return RedirectToPage(
                    "/User/UserMainPage",
                    new { username = user.Username }
                );
            }
            else
            {
                // Biztonsági tartalék 
                return Page();
            }
        }
    }
}
