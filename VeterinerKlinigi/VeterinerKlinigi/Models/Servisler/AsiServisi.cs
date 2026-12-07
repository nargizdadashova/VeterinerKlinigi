using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Dtolar;

namespace VeterinerKlinigi.Servisler;

public interface IAsiServisi
{
    Task<AsiTakvimiDto?> AsiTakvimiGetirAsync(string sahipId, int evcilHayvanId);
    Task<AsiTakvimiDto?> AsiTakvimiGetirAdIleAsync(string sahipId, string hayvanAdi);
}

public class AsiServisi : IAsiServisi
{
    private readonly UygulamaDbContext _context;

    public AsiServisi(UygulamaDbContext context)
    {
        _context = context;
    }

    public async Task<AsiTakvimiDto?> AsiTakvimiGetirAsync(string sahipId, int evcilHayvanId)
    {
        // Sadece bu kullanıcının hayvanı
        var hayvan = await _context.EvcilHayvanlar
            .Where(h => h.Id == evcilHayvanId && h.SahipId == sahipId)
            .Select(h => new { h.Id, h.Ad })
            .FirstOrDefaultAsync();
        if (hayvan == null) return null;

        return await TakvimOlustur(hayvan.Id, hayvan.Ad);
    }

    public async Task<AsiTakvimiDto?> AsiTakvimiGetirAdIleAsync(string sahipId, string hayvanAdi)
    {
        var ad = hayvanAdi.Trim().ToLower();
        var hayvan = await _context.EvcilHayvanlar
            .Where(h => h.SahipId == sahipId && h.Ad.ToLower() == ad)
            .Select(h => new { h.Id, h.Ad })
            .FirstOrDefaultAsync();
        if (hayvan == null) return null;

        return await TakvimOlustur(hayvan.Id, hayvan.Ad);
    }

    private async Task<AsiTakvimiDto> TakvimOlustur(int hayvanId, string hayvanAdi)
    {
        var bugun = DateTime.Today;
        var asilar = await _context.AsiKayitlari
            .Where(a => a.EvcilHayvanId == hayvanId)
            .ToListAsync();

        static AsiDto Donustur(Models.AsiKaydi a) =>
            new(a.Id, a.AsiAdi, a.YapilmaTarihi, a.SonrakiDozTarihi);

        // Geçmiş: yapılmış tüm aşılar (en yeni üstte)
        var gecmis = asilar.OrderByDescending(a => a.YapilmaTarihi).Select(Donustur).ToList();

        // Yaklaşan: sonraki doz tarihi bugün veya ilerisinde olanlar (en yakın üstte)
        var yaklasan = asilar
            .Where(a => a.SonrakiDozTarihi != null && a.SonrakiDozTarihi.Value.Date >= bugun)
            .OrderBy(a => a.SonrakiDozTarihi)
            .Select(Donustur)
            .ToList();

        return new AsiTakvimiDto(hayvanId, hayvanAdi, gecmis, yaklasan);
    }
}