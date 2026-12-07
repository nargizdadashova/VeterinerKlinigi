using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Dtolar;
using VeterinerKlinigi.Servisler;

[ApiController]
[Route("api/randevular")]
[Authorize(Roles = "Uye")]
public class RandevularApiController : ControllerBase
{
    private readonly UygulamaDbContext _context;
    private readonly IRandevuServisi _randevuServisi;

    public RandevularApiController(UygulamaDbContext context, IRandevuServisi randevuServisi)
    {
        _context = context;
        _randevuServisi = randevuServisi;
    }

    private string GirisYapanId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET api/randevular/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RandevuDto>> Getir(int id)
    {
        var dto = await _context.Randevular
            .Where(r => r.Id == id && r.EvcilHayvan.SahipId == GirisYapanId)   // sadece kendi randevusu
            .Select(r => new RandevuDto(r.Id, r.EvcilHayvan.Ad, r.Hizmet.Ad, r.Hekim.AdSoyad,
                                        r.BaslangicZamani, r.SureDakika, r.Ucret, r.Durum.ToString()))
            .FirstOrDefaultAsync();
        if (dto == null) return NotFound(new { hata = "Randevu bulunamadı." });
        return Ok(dto);
    }

    // POST api/randevular   → "Bekliyor" durumunda randevu oluşturur
    [HttpPost]
    public async Task<ActionResult<RandevuDto>> Olustur(RandevuOlusturDto istek)
    {
        var sonuc = await _randevuServisi.OlusturAsync(
            GirisYapanId, istek.EvcilHayvanId, istek.HizmetId, istek.HekimId, istek.Baslangic);

        if (!sonuc.Basarili)
            return BadRequest(new { hata = sonuc.Hata });

        var yeniId = sonuc.Randevu!.Id;
        var dto = await _context.Randevular
            .Where(r => r.Id == yeniId)
            .Select(r => new RandevuDto(r.Id, r.EvcilHayvan.Ad, r.Hizmet.Ad, r.Hekim.AdSoyad,
                                        r.BaslangicZamani, r.SureDakika, r.Ucret, r.Durum.ToString()))
            .FirstAsync();

        return CreatedAtAction(nameof(Getir), new { id = yeniId }, dto);   // 201 Created
    }
}