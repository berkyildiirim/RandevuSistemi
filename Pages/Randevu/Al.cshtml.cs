using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;
using RandevuSistemi.Models;

namespace RandevuSistemi.Pages.Randevu;

public class AlModel : PageModel
{
    private readonly AppDbContext _db;

    public AlModel(AppDbContext db)
    {
        _db = db;
    }

    public Models.Klinik? Klinik { get; set; }
    public List<Hizmet> Hizmetler { get; set; } = new();
    public List<string> MusaitSaatler { get; set; } = new();
    public bool Basarili { get; set; }
    public string? Hata { get; set; }

    [BindProperty(SupportsGet = true)]
    public int Id { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? HizmetId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Tarih { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool Basari { get; set; }

    // Bool olarak bağlamak, boş geldiğinde ("") model binding hatasına yol
    // açıyordu; metin olarak alıp kendimiz yorumluyoruz, daha dayanıklı.
    [BindProperty(SupportsGet = true)]
    public string? Gomulu { get; set; }

    public bool GomuluAktif => string.Equals(Gomulu, "true", StringComparison.OrdinalIgnoreCase);

    [BindProperty]
    public GirdiModel Girdi { get; set; } = new();

    public class GirdiModel
    {
        public int HizmetId { get; set; }
        public string Tarih { get; set; } = "";
        public string SeciliSaat { get; set; } = "";

        [Required(ErrorMessage = "Ad soyad gerekli.")]
        [MaxLength(150)]
        public string HastaAdSoyad { get; set; } = "";

        [Required(ErrorMessage = "Telefon gerekli.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası gir.")]
        public string HastaTelefon { get; set; } = "";
    }

    public async Task<IActionResult> OnGetAsync()
    {
        Klinik = await _db.Klinikler.FirstOrDefaultAsync(k => k.Id == Id && k.AktifMi);
        if (Klinik == null)
        {
            return NotFound();
        }

        Hizmetler = await _db.Hizmetler
            .Where(h => h.KlinikId == Id && h.AktifMi)
            .OrderBy(h => h.Ad)
            .ToListAsync();

        Basarili = Basari;

        if (HizmetId.HasValue && !string.IsNullOrEmpty(Tarih) && DateOnly.TryParse(Tarih, out var tarihDeger))
        {
            MusaitSaatler = await MusaitSaatleriGetirAsync(Id, HizmetId.Value, tarihDeger);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Klinik = await _db.Klinikler.FirstOrDefaultAsync(k => k.Id == Id && k.AktifMi);
        if (Klinik == null)
        {
            return NotFound();
        }

        Hizmetler = await _db.Hizmetler
            .Where(h => h.KlinikId == Id && h.AktifMi)
            .OrderBy(h => h.Ad)
            .ToListAsync();

        if (!DateOnly.TryParse(Girdi.Tarih, out var tarihDeger))
        {
            Hata = "Geçersiz tarih.";
            return Page();
        }

        HizmetId = Girdi.HizmetId;
        Tarih = Girdi.Tarih;
        MusaitSaatler = await MusaitSaatleriGetirAsync(Id, Girdi.HizmetId, tarihDeger);

        if (!TimeSpan.TryParseExact(Girdi.SeciliSaat, @"hh\:mm", null, out var seciliSaat))
        {
            Hata = "Lütfen bir saat seç.";
            return Page();
        }

        var hizmet = await _db.Hizmetler.FirstOrDefaultAsync(h => h.Id == Girdi.HizmetId && h.KlinikId == Id && h.AktifMi);
        if (hizmet == null)
        {
            Hata = "Geçersiz hizmet seçimi.";
            return Page();
        }

        if (!ModelState.IsValid)
        {
            HizmetId = Girdi.HizmetId;
            Tarih = Girdi.Tarih;
            MusaitSaatler = await MusaitSaatleriGetirAsync(Id, Girdi.HizmetId, tarihDeger);
            Hata = "Lütfen ad soyad ve telefon alanlarını doğru şekilde doldur.";
            return Page();
        }

        // Yarış durumuna (iki kişinin aynı anda aynı saati alması) karşı,
        // kaydetmeden hemen önce o saatin hâlâ müsait olup olmadığını tekrar kontrol et.
        var guncelSaatler = await MusaitSaatleriGetirAsync(Id, Girdi.HizmetId, tarihDeger);
        if (!guncelSaatler.Contains(Bicimlendir(seciliSaat)))
        {
            HizmetId = Girdi.HizmetId;
            Tarih = Girdi.Tarih;
            MusaitSaatler = guncelSaatler;
            Hata = "Bu saat az önce dolmuş olabilir, lütfen başka bir saat seç.";
            return Page();
        }

        _db.Randevular.Add(new Models.Randevu
        {
            KlinikId = Id,
            HizmetId = hizmet.Id,
            HastaAdSoyad = Girdi.HastaAdSoyad,
            HastaTelefon = Girdi.HastaTelefon,
            Tarih = tarihDeger,
            BaslangicSaati = seciliSaat,
            BitisSaati = seciliSaat.Add(TimeSpan.FromMinutes(hizmet.SureDk)),
            Durum = RandevuDurumu.Onayli,
        });
        await _db.SaveChangesAsync();

        return RedirectToPage(new { id = Id, basari = true, gomulu = GomuluAktif ? "true" : null });
    }

    private async Task<List<string>> MusaitSaatleriGetirAsync(int klinikId, int hizmetId, DateOnly tarih)
    {
        var sonuc = new List<string>();

        var hizmet = await _db.Hizmetler.FirstOrDefaultAsync(h => h.Id == hizmetId && h.KlinikId == klinikId);
        if (hizmet == null) return sonuc;

        var dowSayi = (int)tarih.DayOfWeek; // Pazar=0, Pazartesi=1, ... Cumartesi=6
        var gun = dowSayi == 0 ? HaftaGunu.Pazar : (HaftaGunu)dowSayi;

        var calismaSaati = await _db.CalismaSaatleri
            .FirstOrDefaultAsync(c => c.KlinikId == klinikId && c.Gun == gun);
        if (calismaSaati == null) return sonuc;

        var mevcutRandevular = await _db.Randevular
            .Where(r => r.KlinikId == klinikId && r.Tarih == tarih && r.Durum == RandevuDurumu.Onayli)
            .ToListAsync();

        var sureDk = TimeSpan.FromMinutes(hizmet.SureDk);
        var simdi = DateTime.Now;
        var bugunMu = tarih == DateOnly.FromDateTime(simdi);

        for (var baslangic = calismaSaati.BaslangicSaati; baslangic + sureDk <= calismaSaati.BitisSaati; baslangic += sureDk)
        {
            var bitis = baslangic + sureDk;

            if (bugunMu && baslangic <= simdi.TimeOfDay)
            {
                continue;
            }

            if (calismaSaati.MolaBaslangic.HasValue && calismaSaati.MolaBitis.HasValue
                && baslangic < calismaSaati.MolaBitis.Value && bitis > calismaSaati.MolaBaslangic.Value)
            {
                continue;
            }

            var cakisiyorMu = mevcutRandevular.Any(r => baslangic < r.BitisSaati && bitis > r.BaslangicSaati);
            if (!cakisiyorMu)
            {
                sonuc.Add(Bicimlendir(baslangic));
            }
        }

        return sonuc;
    }

    private static string Bicimlendir(TimeSpan t) => t.ToString(@"hh\:mm");
}
