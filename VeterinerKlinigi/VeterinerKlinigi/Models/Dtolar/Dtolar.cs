using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Dtolar;

public record HekimDto(int Id, string AdSoyad, string? Uzmanliklar, List<string> Hizmetler);

public record UygunHekimDto(int HekimId, string HekimAdSoyad, List<string> UygunSaatler);

public record AsiDto(int Id, string AsiAdi, DateTime YapilmaTarihi, DateTime? SonrakiDozTarihi);

public record AsiTakvimiDto(int EvcilHayvanId, string HayvanAdi, List<AsiDto> Gecmis, List<AsiDto> Yaklasan);

public record HizmetRaporDto(int HizmetId, string HizmetAdi, int RandevuSayisi, decimal Ciro);

public record RandevuDto(int Id, string HayvanAdi, string HizmetAdi, string HekimAdSoyad,
                         DateTime Baslangic, int SureDakika, decimal Ucret, string Durum);

public class RandevuOlusturDto
{
    [Range(1, int.MaxValue, ErrorMessage = "EvcilHayvanId geçersiz.")]
    public int EvcilHayvanId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "HizmetId geçersiz.")]
    public int HizmetId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "HekimId geçersiz.")]
    public int HekimId { get; set; }

    public DateTime Baslangic { get; set; }
}

public class JetonIstegiDto
{
    [Required(ErrorMessage = "E-posta zorunludur.")]
    public string Eposta { get; set; } = string.Empty;

    [Required(ErrorMessage = "Parola zorunludur.")]
    public string Parola { get; set; } = string.Empty;
}