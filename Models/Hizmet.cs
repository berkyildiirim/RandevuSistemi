using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RandevuSistemi.Models;

// Klinikte verilen hizmet türü (ör. "Muayene - 20 dk").
public class Hizmet
{
    public int Id { get; set; }

    [ForeignKey(nameof(Klinik))]
    public int KlinikId { get; set; }
    public Klinik? Klinik { get; set; }

    [Required, MaxLength(150)]
    public string Ad { get; set; } = "";

    // Randevu takviminde kaç dakikalık yer kaplayacağını belirler.
    public int SureDk { get; set; } = 20;

    public bool AktifMi { get; set; } = true;
}
