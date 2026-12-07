using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Dtolar;
using VeterinerKlinigi.Servisler;

[ApiController]
[Route("api/evcilhayvanlar")]
[Authorize(Roles = "Uye")]
public class HayvanlarApiController : ControllerBase
{
    private readonly IAsiServisi _asiServisi;

    public HayvanlarApiController(IAsiServisi asiServisi)
    {
        _asiServisi = asiServisi;
    }

    // GET api/hayvanlar/1/asilar  → aşı geçmişi ve yaklaşan aşılar
    [HttpGet("{id:int}/asilar")]
    public async Task<ActionResult<AsiTakvimiDto>> AsiTakvimi(int id)
    {
        var sahipId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var sonuc = await _asiServisi.AsiTakvimiGetirAsync(sahipId, id);
        if (sonuc == null)
            return NotFound(new { hata = "Evcil hayvan bulunamadı." });   // başkasının hayvanı da 404
        return Ok(sonuc);
    }
}