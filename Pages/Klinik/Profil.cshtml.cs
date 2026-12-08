using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;

namespace RandevuSistemi.Pages.Klinik;

[Authorize]
public class ProfilModel : PageModel
{
    private readonly AppDbContext _db;

    public ProfilModel(AppDbContext db)
    {
        _db = db;
    }

    private int KlinikId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [BindProperty(SupportsGet = true)]
    public bool KaydedildiMi { get; set; }

    [BindProperty]
    public GirdiModel Girdi { get; set; } = new();

    public class GirdiModel
    {
        [MaxLength(30, ErrorMessage = "Telefon en fazla 30 karakter olabilir.")]
        public string? Telefon { get; set; }

        [MaxLength(300, ErrorMessage = "Adres en fazla 300 karakter olabilir.")]
        public string? Adres { get; set; }

        [MaxLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string? Aciklama { get; set; }
    }

    public async Task OnGetAsync()
    {
        var klinik = await _db.Klinikler.FirstOrDefaultAsync(k => k.Id == KlinikId);
        if (klinik != null)
        {
            Girdi.Telefon = klinik.Telefon;
            Girdi.Adres = klinik.Adres;
            Girdi.Aciklama = klinik.Aciklama;
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var klinik = await _db.Klinikler.FirstOrDefaultAsync(k => k.Id == KlinikId);
        if (klinik == null)
        {
            return NotFound();
        }

        klinik.Telefon = Girdi.Telefon;
        klinik.Adres = Girdi.Adres;
        klinik.Aciklama = Girdi.Aciklama;
        await _db.SaveChangesAsync();

        return RedirectToPage(new { kaydedildiMi = true });
    }
}
