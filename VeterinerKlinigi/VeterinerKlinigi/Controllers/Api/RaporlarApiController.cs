using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Dtolar;
using VeterinerKlinigi.Models;

[ApiController]
[Route("api/raporlar")]
[Authorize(Roles = "Admin")]
public class RaporlarApiController : ControllerBase
{
    private readonly UygulamaDbContext _context;

    public RaporlarApiController(UygulamaDbContext context)
    {
        _context = context;
    }

    // GET api/raporlar/hizmet-ozeti?baslangic=2026-12-01&bitis=2026-12-31
    // → hizmet türüne göre randevu sayısı ve ciro (onaylı + tamamlanan randevular)
    [HttpGet("hizmet-ozeti")]
    public async Task<ActionResult<List<HizmetRaporDto>>> HizmetOzeti(
        [FromQuery] DateTime? baslangic, [FromQuery] DateTime? bitis)
    {
        if (baslangic != null && bitis != null && bitis < baslangic)
            return BadRequest(new { hata = "Bitiş tarihi, başlangıç tarihinden önce olamaz." });

        var sorgu = _context.Randevular
            .Where(r => r.Durum == RandevuDurumu.Onaylandi || r.Durum == RandevuDurumu.Tamamlandi);

        if (baslangic != null)
            sorgu = sorgu.Where(r => r.BaslangicZamani >= baslangic.Value.Date);
        if (bitis != null)
            sorgu = sorgu.Where(r => r.BaslangicZamani < bitis.Value.Date.AddDays(1));

        var rapor = await sorgu
            .GroupBy(r => new { r.HizmetId, r.Hizmet.Ad })
            .Select(g => new HizmetRaporDto(g.Key.HizmetId, g.Key.Ad, g.Count(), g.Sum(r => r.Ucret)))
            .ToListAsync();

        return Ok(rapor.OrderByDescending(x => x.Ciro).ToList());
    }
}