using System.Globalization;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;

namespace RandevuSistemi.Pages.Klinik;

[Authorize]
public class RandevularModel : PageModel
{
    private readonly AppDbContext _db;

    public RandevularModel(AppDbContext db)
    {
        _db = db;
    }

    public List<Models.Randevu> Randevular { get; set; } = new();
    public List<Models.Hizmet> Hizmetler { get; set; } = new();

    private int KlinikId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [BindProperty(SupportsGet = true)]
    public string? Baslangic { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Bitis { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? HizmetId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Arama { get; set; }

    public async Task OnGetAsync()
    {
        Hizmetler = await _db.Hizmetler
            .Where(h => h.KlinikId == KlinikId)
            .OrderBy(h => h.Ad)
            .ToListAsync();

        Randevular = await FiltrelenmisListeyiGetirAsync();
    }

    public async Task<IActionResult> OnGetDisaAktarAsync()
    {
        var liste = await FiltrelenmisListeyiGetirAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Tarih;Saat;Hizmet;Hasta;Telefon;Durum");
        foreach (var r in liste)
        {
            var durum = r.Durum switch
            {
                Models.RandevuDurumu.Onayli => "Onaylı",
                Models.RandevuDurumu.Tamamlandi => "Tamamlandı",
                _ => "İptal",
            };
            sb.AppendLine(string.Join(';', new[]
            {
                r.Tarih.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                $"{r.BaslangicSaati:hh\\:mm}-{r.BitisSaati:hh\\:mm}",
                CsvAlan(r.Hizmet?.Ad ?? ""),
                CsvAlan(r.HastaAdSoyad),
                CsvAlan(r.HastaTelefon),
                durum,
            }));
        }

        // Excel'de Türkçe karakterlerin doğru görünmesi için UTF-8 BOM ekliyoruz.
        var bytes = new UTF8Encoding(true).GetBytes(sb.ToString());
        return File(bytes, "text/csv", $"randevular-{DateTime.Now:yyyy-MM-dd}.csv");
    }

    private static string CsvAlan(string deger) => deger.Contains(';') || deger.Contains('"')
        ? "\"" + deger.Replace("\"", "\"\"") + "\""
        : deger;

    private async Task<List<Models.Randevu>> FiltrelenmisListeyiGetirAsync()
    {
        var sorgu = _db.Randevular
            .Include(r => r.Hizmet)
            .Where(r => r.KlinikId == KlinikId);

        if (HizmetId.HasValue)
        {
            sorgu = sorgu.Where(r => r.HizmetId == HizmetId.Value);
        }

        if (DateOnly.TryParse(Baslangic, out var baslangicTarih))
        {
            sorgu = sorgu.Where(r => r.Tarih >= baslangicTarih);
        }

        if (DateOnly.TryParse(Bitis, out var bitisTarih))
        {
            sorgu = sorgu.Where(r => r.Tarih <= bitisTarih);
        }

        if (!string.IsNullOrWhiteSpace(Arama))
        {
            var arananMetin = Arama.Trim();
            sorgu = sorgu.Where(r => r.HastaAdSoyad.Contains(arananMetin) || r.HastaTelefon.Contains(arananMetin));
        }

        var liste = await sorgu.ToListAsync();

        // SQLite, DateOnly/TimeSpan üzerinden ORDER BY'ı SQL'e çeviremiyor,
        // bu yüzden sıralamayı veri çekildikten sonra bellekte yapıyoruz.
        return liste
            .OrderBy(r => r.Tarih)
            .ThenBy(r => r.BaslangicSaati)
            .ToList();
    }

    public async Task<IActionResult> OnPostIptalAsync(int id)
    {
        var randevu = await _db.Randevular.FirstOrDefaultAsync(r => r.Id == id && r.KlinikId == KlinikId);
        if (randevu != null)
        {
            randevu.Durum = Models.RandevuDurumu.Iptal;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostTamamlaAsync(int id)
    {
        var randevu = await _db.Randevular.FirstOrDefaultAsync(r => r.Id == id && r.KlinikId == KlinikId);
        if (randevu != null)
        {
            randevu.Durum = Models.RandevuDurumu.Tamamlandi;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}
