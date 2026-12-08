using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;
using RandevuSistemi.Models;
using System.Security.Claims;

namespace RandevuSistemi.Pages.Klinik;

[Authorize]
public class PanelModel : PageModel
{
    private readonly AppDbContext _db;

    public PanelModel(AppDbContext db)
    {
        _db = db;
    }

    public string KlinikAdi => User.Identity?.Name ?? "";
    public int KlinikId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public int BugunkuRandevuSayisi { get; set; }
    public int YaklasanRandevuSayisi { get; set; }

    public async Task OnGetAsync()
    {
        var bugun = DateOnly.FromDateTime(DateTime.Now);

        BugunkuRandevuSayisi = await _db.Randevular
            .CountAsync(r => r.KlinikId == KlinikId && r.Durum == RandevuDurumu.Onayli && r.Tarih == bugun);

        YaklasanRandevuSayisi = await _db.Randevular
            .CountAsync(r => r.KlinikId == KlinikId && r.Durum == RandevuDurumu.Onayli && r.Tarih >= bugun);
    }

    public async Task<IActionResult> OnPostCikisAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToPage("Giris");
    }
}
