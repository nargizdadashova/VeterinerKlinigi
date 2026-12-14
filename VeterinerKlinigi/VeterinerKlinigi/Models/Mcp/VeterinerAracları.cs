using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Servisler;

namespace VeterinerKlinigi.Mcp;

[McpServerToolType]
public class VeterinerAraclari
{
    private readonly UygulamaDbContext _context; 
    private readonly IRandevuServisi _randevuServisi;
    private readonly IAsiServisi _asiServisi;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public VeterinerAraclari(UygulamaDbContext context, IRandevuServisi randevuServisi,
                             IAsiServisi asiServisi, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _randevuServisi = randevuServisi;
        _asiServisi = asiServisi;
        _httpContextAccessor = httpContextAccessor;
    }

    // Kullanıcı JETONDAN gelir. Hiçbir araç "sahip id" parametresi almaz.
    private string? GirisYapanId =>
        _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

    [McpServerTool(Name = "hizmetleri_listele"),
     Description("Klinikteki hizmetleri (id, ad, süre, ücret) listeler. " +
                 "uygun_saatler ve randevu_olustur araçları için hizmetId bu listeden alınır.")]
    public async Task<string> HizmetleriListele()
    {
        var hizmetler = await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
        if (hizmetler.Count == 0) return "Tanımlı hizmet yok.";

        var sb = new StringBuilder();
        foreach (var h in hizmetler)
            sb.AppendLine($"[{h.Id}] {h.Ad} - {h.SureDakika} dk - {h.Ucret:N2} TL");
        return sb.ToString();
    }

    [McpServerTool(Name = "hayvanlarim"),
     Description("Giriş yapan kullanıcının kayıtlı evcil hayvanlarını listeler.")]
    public async Task<string> Hayvanlarim()
    {
        var sahipId = GirisYapanId;
        if (sahipId == null) return "Kimlik doğrulanamadı.";

        var hayvanlar = await _context.EvcilHayvanlar
            .Where(h => h.SahipId == sahipId)
            .OrderBy(h => h.Ad)
            .ToListAsync();
        if (hayvanlar.Count == 0) return "Kayıtlı evcil hayvanınız yok.";

        var sb = new StringBuilder();
        foreach (var h in hayvanlar)
            sb.AppendLine($"{h.Ad} - {h.Tur}{(h.Irk != null ? " (" + h.Irk + ")" : "")} - {h.Kilo} kg");
        return sb.ToString();
    }

    [McpServerTool(Name = "uygun_saatler"),
     Description("Belirtilen tarihte, seçilen hizmeti verebilen hekimlerin boş saatlerini listeler.")]
    public async Task<string> UygunSaatler(
        [Description("Hizmetin id değeri (hizmetleri_listele aracından alınır)")] int hizmetId,
        [Description("Tarih, yyyy-MM-dd biçiminde (örn. 2026-12-08)")] string tarih)
    {
        if (!DateTime.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var gun))
            return "Tarih geçersiz. yyyy-MM-dd biçiminde yazın (örn. 2026-12-08).";
        if (gun.Date < DateTime.Today)
            return "Geçmiş bir tarih için uygun saat aranamaz.";

        var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null) return "Hizmet bulunamadı.";

        var saatler = await _randevuServisi.UygunSaatleriGetirAsync(hizmetId, gun);
        if (saatler.Count == 0)
            return $"{gun:dd.MM.yyyy} günü '{hizmet.Ad}' için uygun saat bulunamadı.";

        var sb = new StringBuilder();
        sb.AppendLine($"{gun:dd.MM.yyyy} günü '{hizmet.Ad}' için uygun saatler:");
        foreach (var grup in saatler.GroupBy(s => new { s.HekimId, s.HekimAdSoyad }))
        {
            var liste = string.Join(", ", grup.Select(x => $"{x.Baslangic:HH:mm}-{x.Bitis:HH:mm}"));
            sb.AppendLine($"- {grup.Key.HekimAdSoyad} (hekimId={grup.Key.HekimId}): {liste}");
        }
        return sb.ToString();
    }

    [McpServerTool(Name = "asi_takvimi"),
     Description("Kullanıcının evcil hayvanının geçmiş ve yaklaşan aşılarını döner. " +
                 "Örnek soru: 'Pamuk'un bir sonraki aşısı ne zaman?'")]
    public async Task<string> AsiTakvimi([Description("Evcil hayvanın adı")] string hayvanAdi)
    {
        var sahipId = GirisYapanId;
        if (sahipId == null) return "Kimlik doğrulanamadı.";

        var takvim = await _asiServisi.AsiTakvimiGetirAdIleAsync(sahipId, hayvanAdi);
        if (takvim == null)
            return $"'{hayvanAdi}' adında bir evcil hayvanınız bulunamadı.";

        var sb = new StringBuilder();
        sb.AppendLine($"{takvim.HayvanAdi} - Yaklaşan aşılar:");
        if (takvim.Yaklasan.Count == 0)
            sb.AppendLine("  Planlanmış yaklaşan aşı yok.");
        foreach (var a in takvim.Yaklasan)
            sb.AppendLine($"  {a.AsiAdi}: sonraki doz {a.SonrakiDozTarihi:dd.MM.yyyy}");

        sb.AppendLine("Geçmiş aşılar:");
        if (takvim.Gecmis.Count == 0)
            sb.AppendLine("  Kayıtlı aşı yok.");
        foreach (var a in takvim.Gecmis)
            sb.AppendLine($"  {a.AsiAdi}: {a.YapilmaTarihi:dd.MM.yyyy} tarihinde yapıldı");
        return sb.ToString();
    }

    [McpServerTool(Name = "randevu_olustur"),
     Description("Kullanıcı adına 'Bekliyor' durumunda randevu oluşturur. Çakışma veya uygunsuzluk varsa " +
                 "nedenini açıklar. hizmetId ve hekimId değerleri için önce uygun_saatler aracını kullanın.")]
    public async Task<string> RandevuOlustur(
        [Description("Evcil hayvanın adı")] string hayvanAdi,
        [Description("Hizmetin id değeri")] int hizmetId,
        [Description("Hekimin id değeri (uygun_saatler çıktısındaki hekimId)")] int hekimId,
        [Description("Başlangıç zamanı, yyyy-MM-dd HH:mm biçiminde (örn. 2026-12-08 10:00)")] string baslangic)
    {
        var sahipId = GirisYapanId;
        if (sahipId == null) return "Kimlik doğrulanamadı.";

        if (!DateTime.TryParseExact(baslangic, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var zaman))
            return "Başlangıç zamanı geçersiz. yyyy-MM-dd HH:mm biçiminde yazın (örn. 2026-12-08 10:00).";

        // Hayvan, SADECE bu kullanıcının hayvanları arasından bulunur
        var ad = hayvanAdi.Trim().ToLower();
        var hayvan = await _context.EvcilHayvanlar
            .Where(h => h.SahipId == sahipId && h.Ad.ToLower() == ad)
            .FirstOrDefaultAsync();
        if (hayvan == null)
            return $"'{hayvanAdi}' adında bir evcil hayvanınız bulunamadı.";

        var sonuc = await _randevuServisi.OlusturAsync(sahipId, hayvan.Id, hizmetId, hekimId, zaman);
        if (!sonuc.Basarili)
            return $"Randevu oluşturulamadı: {sonuc.Hata}";

        return $"Randevu oluşturuldu (No: {sonuc.Randevu!.Id}). {hayvan.Ad} için " +
               $"{zaman:dd.MM.yyyy HH:mm} randevusu 'Bekliyor' durumunda, hekim onayı bekleniyor.";
    }
}