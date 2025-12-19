using EdzoSeged.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace EdzoSeged
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //  Kapcsolati karakterlánc betöltése a konfigurációból
            var conn = builder.Configuration.GetConnectionString("DefaultConnection");

            //  SQL Server DbContext regisztrálása EF Core-hoz
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(conn));

            //  Cookie alapú authentikáció beállítása
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = "EdzoSegedAuth";     
                    options.Cookie.HttpOnly = true;            
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Csak HTTPS esetén
                    options.Cookie.SameSite = SameSiteMode.Strict; // CSRF ellen védelem :CSRF védelem: a SameSite=Strict beállítás megakadályozza,
                                                                   // hogy a cookie külsõ oldalról indított kérésekkel elküldõdjön.

                    options.LoginPath = "/Login";               // Belépési oldal
                    options.LogoutPath = "/Index";              // Kilépés után ide megy
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // 30 perc lejárat
                    options.SlidingExpiration = true;            // Aktivitás esetén hosszabbodik
                });

            // Razor Pages támogatás
            builder.Services.AddRazorPages();

            var app = builder.Build();

            //  Hibaoldalak 
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            // Kérések kezelése
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            //  Autentikáció és autorizáció
            app.UseAuthentication();
            app.UseAuthorization();

            //  Oldalak felvétele
            app.MapRazorPages();
            //  Alkalmazás indítása
            app.Run();
        }

    }
}
