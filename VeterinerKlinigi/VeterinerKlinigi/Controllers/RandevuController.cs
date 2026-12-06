using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.GorunumModelleri;
using VeterinerKlinigi.Servisler;

[Authorize(Roles = "Uye")]
public class RandevuController : Controller
{
    private readonly UygulamaDbContext _context;
    private readonly IRandevuServisi _randevuServisi;

    public RandevuController(UygulamaDbContext context, IRandevuServisi randevuServisi)
    {
        _context = context;
        _randevuServisi = randevuServisi;
    }

    private string GirisYapanId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET: Randevu  (üyenin kendi randevuları)
    public async Task<IActionResult> Index()
    {
        var randevular = await _context.Randevular
            .Where(r => r.EvcilHayvan.SahipId == GirisYapanId)
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .Include(r => r.Hekim)
            .OrderByDescending(r => r.BaslangicZamani)
            .ToListAsync();
        return View(randevular);
    }

    // Açılır listeleri doldurur
    private async Task ListeleriYukle()
    {
        var hayvanlar = await _context.EvcilHayvanlar
            .Where(h => h.SahipId == GirisYapanId)
            .OrderBy(h => h.Ad)
            .Select(h => new { h.Id, Ad = h.Ad + " (" + h.Tur + ")" })
            .ToListAsync();
        ViewBag.Hayvanlar = new SelectList(hayvanlar, "Id", "Ad");

        var hizmetler = (await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync())
            .Select(h => new { h.Id, Ad = $"{h.Ad} ({h.SureDakika} dk - {h.Ucret:N2} ₺)" });
        ViewBag.Hizmetler = new SelectList(hizmetler, "Id", "Ad");
    }

    // GET: Randevu/RandevuAl?evcilHayvanId=1&hizmetId=2&tarih=2026-12-07
    public async Task<IActionResult> RandevuAl(int? evcilHayvanId, int? hizmetId, DateTime? tarih)
    {
        await ListeleriYukle();
        var model = new RandevuAlModeli
        {
            EvcilHayvanId = evcilHayvanId,
            HizmetId = hizmetId,
            Tarih = tarih
        };

        // Hizmet ve tarih seçildiyse uygun saatleri getir
        if (hizmetId != null && tarih != null)
        {
            if (tarih.Value.Date < DateTime.Today)
                ModelState.AddModelError(nameof(model.Tarih), "Geçmiş bir tarih seçemezsiniz.");
            else
                model.UygunSaatler = await _randevuServisi.UygunSaatleriGetirAsync(hizmetId.Value, tarih.Value);
        }
        return View(model);
    }

    // POST: Randevu/RandevuOlustur  (bir saat seçilince)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RandevuOlustur(int evcilHayvanId, int hizmetId, int hekimId, DateTime baslangic)
    {
        var sonuc = await _randevuServisi.OlusturAsync(GirisYapanId, evcilHayvanId, hizmetId, hekimId, baslangic);

        if (!sonuc.Basarili)
        {
            TempData["Hata"] = sonuc.Hata;
            return RedirectToAction(nameof(RandevuAl), new { evcilHayvanId, hizmetId, tarih = baslangic.Date.ToString("yyyy-MM-dd") });
        }

        TempData["Basari"] = "Randevunuz oluşturuldu. Hekim onayı bekleniyor.";
        return RedirectToAction(nameof(Index));
    }
}