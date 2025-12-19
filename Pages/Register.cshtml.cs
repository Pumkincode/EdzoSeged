using BCrypt.Net;
using EdzoSeged.Data;
using EdzoSeged.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Linq;

using AppUser = EdzoSeged.Models.AppUser;

namespace EdzoSeged.Pages.Shared
{
    public class RegisterModel : PageModel
    {
        // Adatbázis-kezelõ (Entity Framework Core DbContext)
        private readonly ApplicationDbContext _context;

        // Konstruktor, amely Dependency Injection segítségével kapja meg a DbContext-et
        public RegisterModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // BindProperty: összeköti a Razor Page mezõit az Input property-vel
        // A "Input" objektum fogja tárolni az összes mezõ kitöltött értékét
        [BindProperty]
        public InputModel Input { get; set; } = new();

        // A regisztrációs ûrlap mezõit reprezentáló belsõ osztály
        // Validációs attribútumokkal ellátva
        public class InputModel
        {
            [Required(ErrorMessage = "A felhasználónév megadása kötelezõ.")]
            public string Username { get; set; } = "";

            [Required(ErrorMessage = "Az email megadása kötelezõ.")]
            [EmailAddress(ErrorMessage = "Érvényes email címet adj meg.")]
            public string Email { get; set; } = "";

            [Required(ErrorMessage = "A nem megadása kötelezõ.")]
            public string Gender { get; set; } = "";

            [Range(16, 120, ErrorMessage = "Csak 16 éven felüli felhasználók regisztrálhatnak.")]
            public int Age { get; set; }

            [Required(ErrorMessage = "A szerepkör megadása kötelezõ.")]
            // Csak két értéket enged meg: Felhasználó vagy Edzõ
            [RegularExpression("^(Felhasználó|Edzõ)$")]
            public string Role { get; set; } = "";

            [Required(ErrorMessage = "A jelszó megadása kötelezõ.")]
            [DataType(DataType.Password)]
            [MinLength(6, ErrorMessage = "A jelszónak legalább 6 karakter hosszúnak kell lennie.")]
            public string Password { get; set; } = "";
        }

        // GET kérés kezelése – csak megjeleníti az oldalt
        public void OnGet() { }

        // POST kérés – amikor a felhasználó rákattint a regisztráció gombra
        public IActionResult OnPost()
        {
            // Ha a validáció nem ment át, térjünk vissza az oldalra
            if (!ModelState.IsValid)
                return Page();

            
            var username = Input.Username?.Trim();
            var email = Input.Email?.Trim().ToLowerInvariant();
            var role = Input.Role?.Trim();

            // Alapadatok újraellenõrzése
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(role))
            {
                ModelState.AddModelError(string.Empty, "A felhasználónév, e-mail és szerepkör kötelezõ.");
                return Page();
            }

            // DUPLIKÁLT FELHASZNÁLÓ ELLENÕRZÉSE
            // Username vagy email alapján keresünk meglévõ felhasználót
            var existingUser = _context.Users
                .FirstOrDefault(u => u.Username == username || u.Email.ToLower() == email);

            if (existingUser != null)
            {
                // Ha ugyanazzal az email címmel másik szerepkör létezne  
                if (existingUser.Email.ToLower() == email && existingUser.Role != role)
                {
                    ModelState.AddModelError(string.Empty,
                        "Ehhez az e-mail címhez már tartozik egy másik szerepkör! Minden e-mail címhez csak egy szerepkör engedélyezett.");
                    return Page();
                }

                // Egyéb ütközés esetén
                ModelState.AddModelError(string.Empty, "Ez a felhasználónév vagy e-mail cím már foglalt!");
                return Page();
            }

            //JELSZÓ BIZTONSÁGOS HASH-ELÉSE
            // Bcrypt használata 12-es munkafaktorral – erõs, modern algoritmus
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(Input.Password, workFactor: 12);

            //ÚJ FELHASZNÁLÓ OBJEKTUM LÉTREHOZÁSA
            var user = new AppUser
            {
                Username = username,
                Email = email,
                PasswordHash = hashedPassword,
                Role = role,
                Gender = Input.Gender,
                Age = Input.Age
            };

            // -------------- FELHASZNÁLÓ MENTÉSE ADATBÁZISBA --------------
            _context.Users.Add(user);
            try
            {
                // Mentés  itt kap az új felhasználó automatikusan Id-t
                _context.SaveChanges();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                // Ha valami adatbázis ütközés miatt hibázik
                ModelState.AddModelError(string.Empty, "Hiba a regisztráció során (lehet, hogy a név/email már foglalt).");
                return Page();
            }

            // -------------- EDZÕ SZEREPKÖR SPECIÁLIS KEZELÉSE --------------
            // Ha a felhasználó Edzõ  CoachId  saját Id
            // Így tud az edzõhöz késõbb klienst rendelni a rendszer
            if (user.Role == "Edzõ")
            {
                user.CoachId = user.Id;
                _context.SaveChanges(); // újra mentjük a CoachId-t
            }

            // -------------- SIKERES REGISZTRÁCIÓ --------------
            TempData["SuccessMessage"] = "Sikeres regisztráció! Most már be tudsz lépni.";

            return Page(); // marad ugyanazon az oldalon, és megjelenik a zöld sikerüzenet
        }
    }
}
