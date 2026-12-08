using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;
using RandevuSistemi.Models;

namespace RandevuSistemi.Pages.Klinik;

[Authorize]
public class CalismaSaatleriModel : PageModel
{
    private readonly AppDbContext _db;

    public CalismaSaatleriModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public List<GunModel> Gunler { get; set; } = new();

    public class GunModel
    {
        public HaftaGunu Gun { get; set; }
        public string GunAdi { get; set; } = "";
        public bool Acik { get; set; }
        public string Baslangic { get; set; } = "09:00";
        public string Bitis { get; set; } = "18:00";
        public string? MolaBaslangic { get; set; }
        public string? MolaBitis { get; set; }
    }

    private static readonly (HaftaGunu Gun, string Ad)[] HaftaninGunleri =
    {
        (HaftaGunu.Pazartesi, "Pazartesi"),
        (HaftaGunu.Sali, "Salı"),
        (HaftaGunu.Carsamba, "Çarşamba"),
        (HaftaGunu.Persembe, "Perşembe"),
        (HaftaGunu.Cuma, "Cuma"),
        (HaftaGunu.Cumartesi, "Cumartesi"),
        (HaftaGunu.Pazar, "Pazar"),
    };

    private int KlinikId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task OnGetAsync()
    {
        var mevcut = await _db.CalismaSaatleri
            .Where(c => c.KlinikId == KlinikId)
            .ToListAsync();

        Gunler = HaftaninGunleri.Select(g =>
        {
            var kayit = mevcut.FirstOrDefault(m => m.Gun == g.Gun);
            return new GunModel
            {
                Gun = g.Gun,
                GunAdi = g.Ad,
                Acik = kayit != null,
                Baslangic = kayit != null ? Bicimlendir(kayit.BaslangicSaati) : "09:00",
                Bitis = kayit != null ? Bicimlendir(kayit.BitisSaati) : "18:00",
                MolaBaslangic = kayit?.MolaBaslangic != null ? Bicimlendir(kayit.MolaBaslangic.Value) : null,
                MolaBitis = kayit?.MolaBitis != null ? Bicimlendir(kayit.MolaBitis.Value) : null,
            };
        }).ToList();
    }

    [TempData]
    public string? Mesaj { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        try
        {
            var klinikId = KlinikId;

            var mevcut = await _db.CalismaSaatleri
                .Where(c => c.KlinikId == klinikId)
                .ToListAsync();
            _db.CalismaSaatleri.RemoveRange(mevcut);

            var acikGunSayisi = 0;
            foreach (var gun in Gunler.Where(g => g.Acik))
            {
                acikGunSayisi++;
                _db.CalismaSaatleri.Add(new CalismaSaati
                {
                    KlinikId = klinikId,
                    Gun = gun.Gun,
                    BaslangicSaati = Ayristir(gun.Baslangic),
                    BitisSaati = Ayristir(gun.Bitis),
                    MolaBaslangic = string.IsNullOrWhiteSpace(gun.MolaBaslangic) ? null : Ayristir(gun.MolaBaslangic),
                    MolaBitis = string.IsNullOrWhiteSpace(gun.MolaBitis) ? null : Ayristir(gun.MolaBitis),
                });
            }

            await _db.SaveChangesAsync();

            Mesaj = $"Kaydedildi. {acikGunSayisi} gün açık olarak işaretlendi, gelen Gunler listesi uzunluğu: {Gunler.Count}.";
        }
        catch (Exception ex)
        {
            Mesaj = "HATA: " + ex.Message;
        }

        return RedirectToPage();
    }

    private static string Bicimlendir(TimeSpan t) => t.ToString(@"hh\:mm");

    private static TimeSpan Ayristir(string s)
    {
        if (TimeSpan.TryParseExact(s, @"hh\:mm", CultureInfo.InvariantCulture, out var sonuc))
        {
            return sonuc;
        }
        if (TimeSpan.TryParse(s, CultureInfo.InvariantCulture, out sonuc))
        {
            return sonuc;
        }
        return TimeSpan.Zero;
    }
}
