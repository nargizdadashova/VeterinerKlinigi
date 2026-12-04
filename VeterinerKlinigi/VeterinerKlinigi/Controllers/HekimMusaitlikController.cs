using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.GorunumModelleri;

[Authorize(Roles = "Admin")]
public class HekimMusaitlikController : Controller
{
    private readonly UygulamaDbContext _context;

    public HekimMusaitlikController(UygulamaDbContext context)
    {
        _context = context;
    }

    // Açılır listede Türkçe gün adları göstermek için
    private void GunleriYukle()
    {
        ViewBag.Gunler = new SelectList(new[]
        {
            new { Deger = 1, Ad = "Pazartesi" },
            new { Deger = 2, Ad = "Salı" },
            new { Deger = 3, Ad = "Çarşamba" },
            new { Deger = 4, Ad = "Perşembe" },
            new { Deger = 5, Ad = "Cuma" },
            new { Deger = 6, Ad = "Cumartesi" },
            new { Deger = 0, Ad = "Pazar" }
        }, "Deger", "Ad");
    }

    // GET: HekimMusaitlik?hekimId=2
    public async Task<IActionResult> Index(int hekimId)
    {
        var hekim = await _context.Hekimler.FirstOrDefaultAsync(h => h.Id == hekimId);
        if (hekim == null) return NotFound();

        ViewBag.Hekim = hekim;
        var liste = await _context.HekimMusaitlikleri
            .Where(m => m.HekimId == hekimId)
            .OrderBy(m => m.Gun == DayOfWeek.Sunday ? 7 : (int)m.Gun)   // Pazartesi'den başlasın
            .ThenBy(m => m.BaslangicSaati)
            .ToListAsync();
        return View(liste);
    }

    // GET: HekimMusaitlik/MusaitlikEkle?hekimId=2
    public async Task<IActionResult> MusaitlikEkle(int hekimId)
    {
        var hekim = await _context.Hekimler.FirstOrDefaultAsync(h => h.Id == hekimId);
        if (hekim == null) return NotFound();

        ViewBag.Hekim = hekim;
        GunleriYukle();
        return View(new MusaitlikFormModeli { HekimId = hekimId });
    }

    // POST: HekimMusaitlik/MusaitlikEkle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikEkle(MusaitlikFormModeli model)
    {
        var hekim = await _context.Hekimler.FirstOrDefaultAsync(h => h.Id == model.HekimId);
        if (hekim == null) return NotFound();

        if (ModelState.IsValid)
        {
            var baslangic = model.BaslangicSaati!.Value;
            var bitis = model.BitisSaati!.Value;

            if (bitis <= baslangic)
                ModelState.AddModelError(nameof(model.BitisSaati), "Bitiş saati, başlangıç saatinden sonra olmalıdır.");

            var klinik = await _context.Klinikler.FirstOrDefaultAsync();
            if (klinik != null && (baslangic < klinik.AcilisSaati || bitis > klinik.KapanisSaati))
                ModelState.AddModelError(string.Empty,
                    $"Saatler klinik çalışma saatleri ({klinik.AcilisSaati:hh\\:mm} - {klinik.KapanisSaati:hh\\:mm}) içinde olmalıdır.");

            // Aynı gün başka bir aralıkla çakışıyor mu?
            var cakisiyor = await _context.HekimMusaitlikleri.AnyAsync(m =>
                m.HekimId == model.HekimId &&
                m.Gun == model.Gun &&
                m.BaslangicSaati < bitis &&
                baslangic < m.BitisSaati);
            if (cakisiyor)
                ModelState.AddModelError(string.Empty, "Bu gün için girilen saat aralığı mevcut bir aralıkla çakışıyor.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Hekim = hekim;
            GunleriYukle();
            return View(model);
        }

        _context.HekimMusaitlikleri.Add(new HekimMusaitlik
        {
            HekimId = model.HekimId,
            Gun = model.Gun,
            BaslangicSaati = model.BaslangicSaati!.Value,
            BitisSaati = model.BitisSaati!.Value
        });
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { hekimId = model.HekimId });
    }

    // POST: HekimMusaitlik/MusaitlikSil/4
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikSil(int id)
    {
        var kayit = await _context.HekimMusaitlikleri.FindAsync(id);
        if (kayit == null) return NotFound();

        var hekimId = kayit.HekimId;
        _context.HekimMusaitlikleri.Remove(kayit);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { hekimId });
    }
}