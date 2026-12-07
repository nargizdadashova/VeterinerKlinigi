using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.GorunumModelleri;
using VeterinerKlinigi.Servisler;

[Authorize(Roles = "Admin,Veteriner")]
public class RandevuYonetimController : Controller
{
    private readonly UygulamaDbContext _context;
    private readonly IRandevuServisi _randevuServisi;

    public RandevuYonetimController(UygulamaDbContext context, IRandevuServisi randevuServisi)
    {
        _context = context;
        _randevuServisi = randevuServisi;
    }

    private string GirisYapanId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private bool AdminMi => User.IsInRole("Admin");

    // GET: RandevuYonetim
    public async Task<IActionResult> Index()
    {
        var sorgu = _context.Randevular
            .Include(r => r.EvcilHayvan).ThenInclude(h => h.Sahip)
            .Include(r => r.Hizmet)
            .Include(r => r.Hekim)
            .AsQueryable();

        // Veteriner sadece KENDİ randevularını görür, admin hepsini
        if (!AdminMi)
            sorgu = sorgu.Where(r => r.Hekim.KullaniciId == GirisYapanId);

        // Bekleyenler en üstte (Bekliyor = 0), sonra tarihe göre
        var liste = await sorgu
            .OrderBy(r => r.Durum)
            .ThenBy(r => r.BaslangicZamani)
            .ToListAsync();
        return View(liste);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Onayla(int id) => DurumDegistir(id, RandevuDurumu.Onaylandi);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reddet(int id) => DurumDegistir(id, RandevuDurumu.Reddedildi);

    private async Task<IActionResult> DurumDegistir(int id, RandevuDurumu yeniDurum)
    {
        var sonuc = await _randevuServisi.DurumDegistirAsync(id, yeniDurum, GirisYapanId, AdminMi);
        if (sonuc.Basarili)
            TempData["Basari"] = yeniDurum == RandevuDurumu.Onaylandi ? "Randevu onaylandı." : "Randevu reddedildi.";
        else
            TempData["Hata"] = sonuc.Hata;
        return RedirectToAction(nameof(Index));
    }

    // GET: RandevuYonetim/MuayeneNotu/5   (sadece randevunun kendi hekimi)
    [Authorize(Roles = "Veteriner")]
    public async Task<IActionResult> MuayeneNotu(int id)
    {
        var randevu = await KendiRandevum(id);
        if (randevu == null) return NotFound();

        ViewBag.Randevu = randevu;
        return View(new MuayeneNotuModeli { Id = id, Not = randevu.MuayeneNotu ?? string.Empty });
    }

    // POST: RandevuYonetim/MuayeneNotu/5
    [HttpPost]
    [Authorize(Roles = "Veteriner")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MuayeneNotu(int id, MuayeneNotuModeli model)
    {
        if (id != model.Id) return NotFound();

        var randevu = await KendiRandevum(id);
        if (randevu == null) return NotFound();

        if (ModelState.IsValid)
        {
            var sonuc = await _randevuServisi.TamamlaAsync(id, GirisYapanId, model.Not);
            if (sonuc.Basarili)
            {
                TempData["Basari"] = "Muayene notu kaydedildi, randevu tamamlandı.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, sonuc.Hata!);
        }

        ViewBag.Randevu = randevu;
        return View(model);
    }

    // Randevu, giriş yapan veterinerin kendi randevusu mu?
    private Task<Randevu?> KendiRandevum(int id) =>
        _context.Randevular
            .Include(r => r.EvcilHayvan).Include(r => r.Hizmet)
            .FirstOrDefaultAsync(r => r.Id == id && r.Hekim.KullaniciId == GirisYapanId);
}