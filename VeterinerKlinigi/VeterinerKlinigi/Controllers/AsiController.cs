using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.GorunumModelleri;

[Authorize(Roles = "Uye")]
public class AsiController : Controller
{
    private readonly UygulamaDbContext _context;

    public AsiController(UygulamaDbContext context)
    {
        _context = context;
    }

    private string GirisYapanId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Sadece kendi hayvanlarının aşıları
    private IQueryable<AsiKaydi> BenimAsilarim =>
        _context.AsiKayitlari.Where(a => a.EvcilHayvan.SahipId == GirisYapanId);

    // Hayvan gerçekten benim mi?
    private Task<EvcilHayvan?> HayvanBul(int hayvanId) =>
        _context.EvcilHayvanlar.FirstOrDefaultAsync(h => h.Id == hayvanId && h.SahipId == GirisYapanId);

    private void TarihKontrolu(AsiFormModeli model)
    {
        if (model.YapilmaTarihi > DateTime.Today)
            ModelState.AddModelError(nameof(model.YapilmaTarihi), "Yapıldığı tarih gelecekte olamaz.");
        if (model.SonrakiDozTarihi != null && model.SonrakiDozTarihi < model.YapilmaTarihi)
            ModelState.AddModelError(nameof(model.SonrakiDozTarihi), "Sonraki doz tarihi, yapıldığı tarihten önce olamaz.");
    }

    // GET: Asi?hayvanId=5
    public async Task<IActionResult> Index(int hayvanId)
    {
        var hayvan = await HayvanBul(hayvanId);
        if (hayvan == null) return NotFound();

        ViewBag.Hayvan = hayvan;
        var asilar = await BenimAsilarim
            .Where(a => a.EvcilHayvanId == hayvanId)
            .OrderByDescending(a => a.YapilmaTarihi)
            .ToListAsync();
        return View(asilar);
    }

    // GET: Asi/AsiEkle?hayvanId=5
    public async Task<IActionResult> AsiEkle(int hayvanId)
    {
        if (await HayvanBul(hayvanId) == null) return NotFound();
        return View(new AsiFormModeli { EvcilHayvanId = hayvanId });
    }

    // POST: Asi/AsiEkle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiEkle(AsiFormModeli model)
    {
        // hayvanId formdan geldiği için burada da sahiplik kontrolü şart
        if (await HayvanBul(model.EvcilHayvanId) == null) return NotFound();

        TarihKontrolu(model);
        if (!ModelState.IsValid) return View(model);

        _context.AsiKayitlari.Add(new AsiKaydi
        {
            EvcilHayvanId = model.EvcilHayvanId,
            AsiAdi = model.AsiAdi,
            YapilmaTarihi = model.YapilmaTarihi!.Value,
            SonrakiDozTarihi = model.SonrakiDozTarihi
        });
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { hayvanId = model.EvcilHayvanId });
    }

    // GET: Asi/AsiDuzenle/3
    public async Task<IActionResult> AsiDuzenle(int? id)
    {
        if (id == null) return NotFound();

        var asi = await BenimAsilarim.FirstOrDefaultAsync(a => a.Id == id);
        if (asi == null) return NotFound();

        return View(new AsiFormModeli
        {
            Id = asi.Id,
            EvcilHayvanId = asi.EvcilHayvanId,
            AsiAdi = asi.AsiAdi,
            YapilmaTarihi = asi.YapilmaTarihi,
            SonrakiDozTarihi = asi.SonrakiDozTarihi
        });
    }

    // POST: Asi/AsiDuzenle/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiDuzenle(int id, AsiFormModeli model)
    {
        if (id != model.Id) return NotFound();

        var asi = await BenimAsilarim.FirstOrDefaultAsync(a => a.Id == id);
        if (asi == null) return NotFound();

        TarihKontrolu(model);
        if (!ModelState.IsValid)
        {
            model.EvcilHayvanId = asi.EvcilHayvanId;   // hayvanı formdan değil kayıttan al
            return View(model);
        }

        asi.AsiAdi = model.AsiAdi;
        asi.YapilmaTarihi = model.YapilmaTarihi!.Value;
        asi.SonrakiDozTarihi = model.SonrakiDozTarihi;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { hayvanId = asi.EvcilHayvanId });
    }

    // GET: Asi/AsiSil/3
    public async Task<IActionResult> AsiSil(int? id)
    {
        if (id == null) return NotFound();

        var asi = await BenimAsilarim.Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (asi == null) return NotFound();

        return View(asi);
    }

    // POST: Asi/AsiSil/3
    [HttpPost, ActionName("AsiSil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiSilOnay(int id)
    {
        var asi = await BenimAsilarim.FirstOrDefaultAsync(a => a.Id == id);
        if (asi == null) return NotFound();

        var hayvanId = asi.EvcilHayvanId;
        _context.AsiKayitlari.Remove(asi);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { hayvanId });
    }
}