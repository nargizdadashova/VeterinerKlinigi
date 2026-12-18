using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Dtolar;
using VeterinerKlinigi.Servisler;

[ApiController]
[Route("api/hekimler")]
public class HekimlerApiController : ControllerBase
{
    private readonly UygulamaDbContext _context;
    private readonly IRandevuServisi _randevuServisi;

    public HekimlerApiController(UygulamaDbContext context, IRandevuServisi randevuServisi)
    {
        _context = context;
        _randevuServisi = randevuServisi;
    }

    // tüm veterinerler
    [HttpGet]
    public async Task<ActionResult<List<HekimDto>>> TumHekimler()
    {
        var hekimler = await _context.Hekimler
            .OrderBy(h => h.AdSoyad)
            .Select(h => new HekimDto(
                h.Id,
                h.AdSoyad,
                h.Uzmanliklar,
                h.Hizmetler.Select(x => x.Hizmet.Ad).ToList()))
            .ToListAsync();
        return Ok(hekimler);
    }

    
    //  belirli tarihte, seçilen hizmet için uygun hekimler ve saatlerini gosterir
    [HttpGet("uygun")]
    public async Task<ActionResult<List<UygunHekimDto>>> UygunHekimler(
        [FromQuery] int hizmetId, [FromQuery] DateTime? tarih)
    {
        if (tarih == null)
            return BadRequest(new { hata = "tarih zorunludur ornek:2026-12-12" });
        if (tarih.Value.Date < DateTime.Today)
            return BadRequest(new { hata = "Geçmiş bir tarih seçilemez." });
        if (!await _context.Hizmetler.AnyAsync(h => h.Id == hizmetId))
            return NotFound(new { hata = "Hizmet bulunamadı." });

        var saatler = await _randevuServisi.UygunSaatleriGetirAsync(hizmetId, tarih.Value);

        var sonuc = saatler
            .GroupBy(s => new { s.HekimId, s.HekimAdSoyad })
            .Select(g => new UygunHekimDto(
                g.Key.HekimId,
                g.Key.HekimAdSoyad,
                g.Select(x => $"{x.Baslangic:HH:mm}-{x.Bitis:HH:mm}").ToList()))
            .ToList();
        return Ok(sonuc);
    }
}