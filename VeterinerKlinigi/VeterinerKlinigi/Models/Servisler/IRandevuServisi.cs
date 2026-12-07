using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Servisler;

// Bir hekimin boş olduğu bir zaman aralığı
public record UygunSaat(int HekimId, string HekimAdSoyad, DateTime Baslangic, DateTime Bitis);

// Bir işlemin sonucu: başarılı mı, değilse nedeni ne?
public class IslemSonucu
{
    public bool Basarili { get; init; }
    public string? Hata { get; init; }
    public Randevu? Randevu { get; init; }

    public static IslemSonucu Basari(Randevu randevu) => new() { Basarili = true, Randevu = randevu };
    public static IslemSonucu Basarisiz(string hata) => new() { Basarili = false, Hata = hata };
}

public interface IRandevuServisi
{
    // Seçilen tarihte, seçilen hizmeti verebilen hekimlerin boş saatleri
    Task<List<UygunSaat>> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih);

    // "Bekliyor" durumunda randevu oluşturur; uygun değilse nedenini döndürür
    Task<IslemSonucu> OlusturAsync(string sahipId, int evcilHayvanId, int hizmetId, int hekimId, DateTime baslangic);

    // Randevuyu onaylar veya reddeder (admin ya da randevunun hekimi)
    Task<IslemSonucu> DurumDegistirAsync(int randevuId, RandevuDurumu yeniDurum, string islemYapanId, bool adminMi);
    // Onaylı randevuya muayene notu girer ve randevuyu "Tamamlandı" yapar
    Task<IslemSonucu> TamamlaAsync(int randevuId, string hekimKullaniciId, string muayeneNotu);
}