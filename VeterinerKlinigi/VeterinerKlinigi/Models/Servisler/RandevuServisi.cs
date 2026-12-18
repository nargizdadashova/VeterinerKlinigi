using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Servisler;

public class RandevuServisi : IRandevuServisi
{
    private const int BirimDk = 30;   // Uygun saatler 30 dakikalık adımlarla önerilir
    private readonly UygulamaDbContext _context;

    public RandevuServisi(UygulamaDbContext context)
    {
        _context = context;
    }

    // iki aralığın çakışıp çakışmadığına bakar
    private static bool Cakisiyor(DateTime baslangic1, DateTime bitis1, DateTime baslangic2, DateTime bitis2)
        => baslangic1 < bitis2 && baslangic2 < bitis1;

    
    private static readonly RandevuDurumu[] YerTutanDurumlar =
        { RandevuDurumu.Bekliyor, RandevuDurumu.Onaylandi };

    public async Task<List<UygunSaat>> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih)
    {
        var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null) return new List<UygunSaat>();

        var gunBasi = tarih.Date;
        var gunSonu = gunBasi.AddDays(1);
        var gun = gunBasi.DayOfWeek;

        // Hizmeti verebilen hekimler ve  müsaitlikleri
        var hekimler = await _context.Hekimler
            .Where(h => h.Hizmetler.Any(x => x.HizmetId == hizmetId))
            .Include(h => h.Musaitlikler.Where(m => m.Gun == gun))
            .ToListAsync();

        //  dolu randevular
        var randevular = await _context.Randevular
            .Where(r => r.BaslangicZamani >= gunBasi && r.BaslangicZamani < gunSonu
                        && YerTutanDurumlar.Contains(r.Durum))
            .ToListAsync();

        var simdi = DateTime.Now;
        var sonuc = new List<UygunSaat>();

        foreach (var hekim in hekimler)
        {
            var hekiminRandevulari = randevular.Where(r => r.HekimId == hekim.Id).ToList();

            foreach (var musaitlik in hekim.Musaitlikler)
            {
                var aralikBitisi = gunBasi + musaitlik.BitisSaati;
                for (var s = gunBasi + musaitlik.BaslangicSaati;
                     s.AddMinutes(hizmet.SureDakika) <= aralikBitisi;
                     s = s.AddMinutes(BirimDk))
                {
                    var e = s.AddMinutes(hizmet.SureDakika);
                    if (s <= simdi) continue;   // geçmiş saatleri önerme

                    var dolu = hekiminRandevulari.Any(r =>
                        Cakisiyor(s, e, r.BaslangicZamani, r.BaslangicZamani.AddMinutes(r.SureDakika)));
                    if (!dolu)
                        sonuc.Add(new UygunSaat(hekim.Id, hekim.AdSoyad, s, e));
                }
            }
        }
        return sonuc.OrderBy(x => x.Baslangic).ThenBy(x => x.HekimAdSoyad).ToList();
    }
    // randevu oluşturma
    public async Task<IslemSonucu> OlusturAsync(string sahipId, int evcilHayvanId, int hizmetId, int hekimId, DateTime baslangic)
    {
        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(h => h.Id == evcilHayvanId && h.SahipId == sahipId);
        if (hayvan == null)
            return IslemSonucu.Basarisiz("Evcil hayvan bulunamadı veya size ait değil.");

        var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null)
            return IslemSonucu.Basarisiz("Hizmet bulunamadı.");

        var hekim = await _context.Hekimler
            .Include(h => h.Hizmetler)
            .Include(h => h.Musaitlikler)
            .FirstOrDefaultAsync(h => h.Id == hekimId);
        if (hekim == null)
            return IslemSonucu.Basarisiz("Hekim bulunamadı.");

        if (!hekim.Hizmetler.Any(x => x.HizmetId == hizmetId))
            return IslemSonucu.Basarisiz($"{hekim.AdSoyad}, '{hizmet.Ad}' hizmetini vermiyor.");

        //  Geçmişe randevu oluşmaz
        if (baslangic <= DateTime.Now)
            return IslemSonucu.Basarisiz("Geçmiş bir zamana randevu alınamaz.");

        var bitis = baslangic.AddMinutes(hizmet.SureDakika);

        //  Hekim o gün o saatler arasında çalışıp çalışmadığına bakar
        var musait = hekim.Musaitlikler.Any(m =>
            m.Gun == baslangic.DayOfWeek
            && bitis.Date == baslangic.Date
            && m.BaslangicSaati <= baslangic.TimeOfDay
            && bitis.TimeOfDay <= m.BitisSaati);
        if (!musait)
            return IslemSonucu.Basarisiz(
                $"{hekim.AdSoyad}, {baslangic:dd.MM.yyyy} günü {baslangic:HH:mm}-{bitis:HH:mm} aralığında çalışmıyor.");

        
        var gunBasi = baslangic.Date;
        var gunSonu = gunBasi.AddDays(1);
        var gununRandevulari = await _context.Randevular
            .Where(r => r.BaslangicZamani >= gunBasi && r.BaslangicZamani < gunSonu
                        && YerTutanDurumlar.Contains(r.Durum)
                        && (r.HekimId == hekimId || r.EvcilHayvanId == evcilHayvanId))
            .ToListAsync();

        var hekimCakisma = gununRandevulari.FirstOrDefault(r =>
            r.HekimId == hekimId
            && Cakisiyor(baslangic, bitis, r.BaslangicZamani, r.BaslangicZamani.AddMinutes(r.SureDakika)));
        if (hekimCakisma != null)
            return IslemSonucu.Basarisiz(
                $"{hekim.AdSoyad}, {hekimCakisma.BaslangicZamani:HH:mm}-" +
                $"{hekimCakisma.BaslangicZamani.AddMinutes(hekimCakisma.SureDakika):HH:mm} arasında başka bir randevuya sahip.");

        //Aynı hayvanın aynı saatte başka randevusunun olup olmadığına bakar
        var hayvanCakisma = gununRandevulari.FirstOrDefault(r =>
            r.EvcilHayvanId == evcilHayvanId
            && Cakisiyor(baslangic, bitis, r.BaslangicZamani, r.BaslangicZamani.AddMinutes(r.SureDakika)));
        if (hayvanCakisma != null)
            return IslemSonucu.Basarisiz(
                $"{hayvan.Ad} için {hayvanCakisma.BaslangicZamani:HH:mm} saatinde zaten bir randevu var.");

        // randevu "Bekliyor" olarak oluşturulur

        var randevu = new Randevu
        {
            EvcilHayvanId = evcilHayvanId,
            HizmetId = hizmetId,
            HekimId = hekimId,
            BaslangicZamani = baslangic,
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret,
            Durum = RandevuDurumu.Bekliyor,
            OlusturmaZamani = DateTime.Now
        };
        _context.Randevular.Add(randevu);
        await _context.SaveChangesAsync();
        return IslemSonucu.Basari(randevu);
    }

    public async Task<IslemSonucu> DurumDegistirAsync(int randevuId, RandevuDurumu yeniDurum, string islemYapanId, bool adminMi)
    {
        if (yeniDurum != RandevuDurumu.Onaylandi && yeniDurum != RandevuDurumu.Reddedildi)
            return IslemSonucu.Basarisiz("Randevu yalnızca onaylanabilir veya reddedilebilir.");

        var randevu = await _context.Randevular
            .Include(r => r.Hekim)
            .FirstOrDefaultAsync(r => r.Id == randevuId);
        if (randevu == null)
            return IslemSonucu.Basarisiz("Randevu bulunamadı.");

        // Admin ya da randevunun kendi hekimi
        if (!adminMi && randevu.Hekim.KullaniciId != islemYapanId)
            return IslemSonucu.Basarisiz("Bu randevu üzerinde işlem yapma yetkiniz yok.");

        if (randevu.Durum != RandevuDurumu.Bekliyor)
            return IslemSonucu.Basarisiz("Sadece 'Bekliyor' durumundaki randevular onaylanabilir veya reddedilebilir.");

        randevu.Durum = yeniDurum;
        await _context.SaveChangesAsync();
        return IslemSonucu.Basari(randevu);
    }

    public async Task<IslemSonucu> TamamlaAsync(int randevuId, string hekimKullaniciId, string muayeneNotu)
    {
        if (string.IsNullOrWhiteSpace(muayeneNotu))
            return IslemSonucu.Basarisiz("Muayene notu boş olamaz.");

        var randevu = await _context.Randevular
            .Include(r => r.Hekim)
            .FirstOrDefaultAsync(r => r.Id == randevuId);
        if (randevu == null)
            return IslemSonucu.Basarisiz("Randevu bulunamadı.");

        // Sadece randevunun kendi hekimi not girebilir
        if (randevu.Hekim.KullaniciId != hekimKullaniciId)
            return IslemSonucu.Basarisiz("Bu randevuya muayene notu girme yetkiniz yok.");

        if (randevu.Durum != RandevuDurumu.Onaylandi)
            return IslemSonucu.Basarisiz("Muayene notu yalnızca onaylanmış randevulara girilebilir.");

        randevu.MuayeneNotu = muayeneNotu.Trim();
        randevu.Durum = RandevuDurumu.Tamamlandi;
        await _context.SaveChangesAsync();
        return IslemSonucu.Basari(randevu);
    }
}