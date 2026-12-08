using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RandevuSistemi.Models;

public enum RandevuDurumu
{
    Onayli = 0,
    Iptal = 1,
    Tamamlandi = 2
}

// Tek bir randevu kaydı. Hasta için ayrı bir tablo yok (v1'de bilerek basit
// tutuldu) - ad/telefon direkt burada tutuluyor.
public class Randevu
{
    public int Id { get; set; }

    [ForeignKey(nameof(Klinik))]
    public int KlinikId { get; set; }
    public Klinik? Klinik { get; set; }

    [ForeignKey(nameof(Hizmet))]
    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }

    [Required, MaxLength(150)]
    public string HastaAdSoyad { get; set; } = "";

    [Required, MaxLength(30)]
    public string HastaTelefon { get; set; } = "";

    public DateOnly Tarih { get; set; }
    public TimeSpan BaslangicSaati { get; set; }
    public TimeSpan BitisSaati { get; set; }

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Onayli;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
}
