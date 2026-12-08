using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;

namespace RandevuSistemi.Pages.Klinik;

[Authorize]
public class HizmetlerModel : PageModel
{
    private readonly AppDbContext _db;

    public HizmetlerModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public YeniHizmetModel YeniHizmet { get; set; } = new();

    public List<Models.Hizmet> Hizmetler { get; set; } = new();

    public class YeniHizmetModel
    {
        [Required(ErrorMessage = "Hizmet adı gerekli.")]
        [MaxLength(150)]
        public string Ad { get; set; } = "";

        [Range(5, 480, ErrorMessage = "Süre 5 ile 480 dakika arasında olmalı.")]
        public int SureDk { get; set; } = 20;
    }

    private int KlinikId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task OnGetAsync()
    {
        await YukleAsync();
    }

    public async Task<IActionResult> OnPostEkleAsync()
    {
        if (!ModelState.IsValid)
        {
            await YukleAsync();
            return Page();
        }

        _db.Hizmetler.Add(new Models.Hizmet
        {
            KlinikId = KlinikId,
            Ad = YeniHizmet.Ad,
            SureDk = YeniHizmet.SureDk,
        });
        await _db.SaveChangesAsync();

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDurumAsync(int id)
    {
        var hizmet = await _db.Hizmetler.FirstOrDefaultAsync(h => h.Id == id && h.KlinikId == KlinikId);
        if (hizmet != null)
        {
            hizmet.AktifMi = !hizmet.AktifMi;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSilAsync(int id)
    {
        var hizmet = await _db.Hizmetler.FirstOrDefaultAsync(h => h.Id == id && h.KlinikId == KlinikId);
        if (hizmet != null)
        {
            _db.Hizmetler.Remove(hizmet);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    private async Task YukleAsync()
    {
        Hizmetler = await _db.Hizmetler
            .Where(h => h.KlinikId == KlinikId)
            .OrderBy(h => h.Ad)
            .ToListAsync();
    }
}
