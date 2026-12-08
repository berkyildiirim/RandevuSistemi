using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;
using System.Security.Claims;

namespace RandevuSistemi.Pages.Klinik;

public class KayitModel : PageModel
{
    private readonly AppDbContext _db;

    public KayitModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public GirdiModel Girdi { get; set; } = new();

    public class GirdiModel
    {
        [Required(ErrorMessage = "Klinik adı gerekli.")]
        [MaxLength(150)]
        public string Ad { get; set; } = "";

        [Required(ErrorMessage = "E-posta gerekli.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi gir.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Şifre gerekli.")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalı.")]
        public string Sifre { get; set; } = "";

        [Phone(ErrorMessage = "Geçerli bir telefon numarası gir.")]
        public string? Telefon { get; set; }

        [MaxLength(300)]
        public string? Adres { get; set; }
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var emailVarMi = await _db.Klinikler.AnyAsync(k => k.Email == Girdi.Email);
        if (emailVarMi)
        {
            ModelState.AddModelError(string.Empty, "Bu e-posta ile zaten bir hesap var.");
            return Page();
        }

        var hasher = new PasswordHasher<Models.Klinik>();
        var klinik = new Models.Klinik
        {
            Ad = Girdi.Ad,
            Email = Girdi.Email,
            Telefon = Girdi.Telefon,
            Adres = Girdi.Adres,
        };
        klinik.SifreHash = hasher.HashPassword(klinik, Girdi.Sifre);

        _db.Klinikler.Add(klinik);
        await _db.SaveChangesAsync();

        await GirisYapCerezi(klinik);

        return RedirectToPage("Panel");
    }

    private async Task GirisYapCerezi(Models.Klinik klinik)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, klinik.Id.ToString()),
            new(ClaimTypes.Name, klinik.Ad),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }
}
