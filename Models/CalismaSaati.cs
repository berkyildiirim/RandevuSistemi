using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RandevuSistemi.Models;

public enum HaftaGunu
{
    Pazartesi = 1,
    Sali = 2,
    Carsamba = 3,
    Persembe = 4,
    Cuma = 5,
    Cumartesi = 6,
    Pazar = 7
}

// Kliniğin haftanın hangi günü, kaçtan kaça kadar açık olduğunu tutar.
public class CalismaSaati
{
    public int Id { get; set; }

    [ForeignKey(nameof(Klinik))]
    public int KlinikId { get; set; }
    public Klinik? Klinik { get; set; }

    public HaftaGunu Gun { get; set; }

    public TimeSpan BaslangicSaati { get; set; }
    public TimeSpan BitisSaati { get; set; }

    // Öğle arası gibi bir mola varsa (opsiyonel), bu aralıkta randevu verilmez.
    public TimeSpan? MolaBaslangic { get; set; }
    public TimeSpan? MolaBitis { get; set; }
}
