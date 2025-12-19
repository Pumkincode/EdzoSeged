// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// wwwroot/js/site.js

// wwwroot/js/site.js

document.addEventListener("DOMContentLoaded", function () {
    // Jelszó megjelenítés checkbox
    const showPasswordCheckbox = document.getElementById("showPassword");
    const passwordInput = document.getElementById("Password");

    if (showPasswordCheckbox && passwordInput) {
        showPasswordCheckbox.addEventListener("change", function () {
            passwordInput.type = this.checked ? "text" : "password";
        });
    }

    // Életkor ellenőrzés
    const ageInput = document.getElementById('Age');
    if (ageInput) {
        ageInput.addEventListener('input', function () {
            if (this.value < 16) {
                this.setCustomValidity("Csak 16 éven felüli felhasználók regisztrálhatnak.");
            } else {
                this.setCustomValidity('');
            }
        });
    }
});
