namespace VeterinerKlinigi.Models;

public class Randevu
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public EvcilHayvan EvcilHayvan { get; set; } = null!;
    public int HizmetId { get; set; }
    public Hizmet Hizmet { get; set; } = null!;
    public int HekimId { get; set; }
    public Hekim Hekim { get; set; } = null!;
    public DateTime BaslangicZamani { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;
    public string? MuayeneNotu { get; set; }
    public DateTime OlusturmaZamani { get; set; } = DateTime.Now;
}
