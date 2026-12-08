using System.ComponentModel.DataAnnotations;

namespace RandevuSistemi.Models;

// Her kayıt = bir müşteri klinik (multi-tenant yapının temeli).
public class Klinik
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Ad { get; set; } = "";

    [Required, MaxLength(200)]
    public string Email { get; set; } = "";

    [Required]
    public string SifreHash { get; set; } = "";

    [MaxLength(30)]
    public string? Telefon { get; set; }

    [MaxLength(300)]
    public string? Adres { get; set; }

    [MaxLength(500)]
    public string? Aciklama { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public bool AktifMi { get; set; } = true;

    public List<CalismaSaati> CalismaSaatleri { get; set; } = new();
    public List<Hizmet> Hizmetler { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
}
