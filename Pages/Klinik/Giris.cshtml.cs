using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;

namespace RandevuSistemi.Pages.Klinik;

public class GirisModel : PageModel
{
    private readonly AppDbContext _db;

    public GirisModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public GirdiModel Girdi { get; set; } = new();

    public class GirdiModel
    {
        [Required(ErrorMessage = "E-posta gerekli.")]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Şifre gerekli.")]
        public string Sifre { get; set; } = "";
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var klinik = await _db.Klinikler.FirstOrDefaultAsync(k => k.Email == Girdi.Email);
        if (klinik == null)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return Page();
        }

        var hasher = new PasswordHasher<Models.Klinik>();
        var sonuc = hasher.VerifyHashedPassword(klinik, klinik.SifreHash, Girdi.Sifre);
        if (sonuc == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return Page();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, klinik.Id.ToString()),
            new(ClaimTypes.Name, klinik.Ad),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return RedirectToPage("Panel");
    }
}
