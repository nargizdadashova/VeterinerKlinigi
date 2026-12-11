using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.GorunumModelleri;

[Authorize(Roles = "Admin")]
public class HekimController : Controller
{
    private readonly UygulamaDbContext _context;
    private readonly UserManager<Kullanici> _kullaniciYoneticisi;

    public HekimController(UygulamaDbContext context, UserManager<Kullanici> kullaniciYoneticisi)
    {
        _context = context;
        _kullaniciYoneticisi = kullaniciYoneticisi;
    }

    // Formdaki hizmet kutucukları için hizmetleri veritabanından yükler
    private async Task HizmetleriYukle()
    {
        ViewBag.Hizmetler = await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
    }

    // GET: Hekim
    public async Task<IActionResult> Index()
    {
        var hekimler = await _context.Hekimler
            .Include(h => h.Kullanici)
            .Include(h => h.Hizmetler).ThenInclude(x => x.Hizmet)
            .ToListAsync();
        return View(hekimler);

    }

    // GET: Hekim/HekimDetay/5
    public async Task<IActionResult> HekimDetay(int? id)
    {
        if (id == null) return NotFound();

        var hekim = await _context.Hekimler
            .Include(h => h.Hizmetler).ThenInclude(x => x.Hizmet)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (hekim == null) return NotFound();

        return View(hekim);
    }

    // GET: Hekim/HekimEkle
    public async Task<IActionResult> HekimEkle()
    {
        await HizmetleriYukle();
        return View(new HekimOlusturModeli());
    }

    // POST: Hekim/HekimEkle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HekimEkle(HekimOlusturModeli model)
    {
        if (!ModelState.IsValid)
        {
            await HizmetleriYukle();
            return View(model);
        }

        // 1) Giriş hesabını oluştur
        var kullanici = new Kullanici
        {
            UserName = model.Eposta,
            Email = model.Eposta,
            EmailConfirmed = true,
            AdSoyad = model.AdSoyad
        };
        var sonuc = await _kullaniciYoneticisi.CreateAsync(kullanici, model.Parola);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError(string.Empty, hata.Description);
            await HizmetleriYukle();
            return View(model);
        }

        // 2) Veteriner rolünü ver...
        await _kullaniciYoneticisi.AddToRoleAsync(kullanici, "Veteriner");

        // 3) Hekim kaydını oluştur ve hesaba bağla
        var hekim = new Hekim
        {
            AdSoyad = model.AdSoyad,
            Uzmanliklar = model.Uzmanliklar,
            KullaniciId = kullanici.Id
        };

        // 4) Seçilen hizmetleri bağla
        foreach (var hizmetId in model.SecilenHizmetIdleri)
            hekim.Hizmetler.Add(new HekimHizmet { HizmetId = hizmetId });

        _context.Hekimler.Add(hekim);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Hekim/HekimDuzenle/5
    public async Task<IActionResult> HekimDuzenle(int? id)
    {
        if (id == null) return NotFound();

        var hekim = await _context.Hekimler
            .Include(h => h.Hizmetler)
            .FirstOrDefaultAsync(h => h.Id == id);
        if (hekim == null) return NotFound();

        var model = new HekimDuzenleModeli
        {
            Id = hekim.Id,
            AdSoyad = hekim.AdSoyad,
            Uzmanliklar = hekim.Uzmanliklar,
            SecilenHizmetIdleri = hekim.Hizmetler.Select(x => x.HizmetId).ToList()
        };
        await HizmetleriYukle();
        return View(model);
    }

    // POST: Hekim/HekimDuzenle/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HekimDuzenle(int id, HekimDuzenleModeli model)
    {
        if (id != model.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            await HizmetleriYukle();
            return View(model);
        }

        var hekim = await _context.Hekimler
            .Include(h => h.Hizmetler)
            .FirstOrDefaultAsync(h => h.Id == id);
        if (hekim == null) return NotFound();

        hekim.AdSoyad = model.AdSoyad;
        hekim.Uzmanliklar = model.Uzmanliklar;

        // Artık seçili olmayan hizmetleri sil
        var silinecekler = hekim.Hizmetler
            .Where(x => !model.SecilenHizmetIdleri.Contains(x.HizmetId))
            .ToList();
        _context.HekimHizmetleri.RemoveRange(silinecekler);

        // Yeni seçilenleri ekle
        var mevcutIdler = hekim.Hizmetler.Select(x => x.HizmetId).ToList();
        foreach (var hizmetId in model.SecilenHizmetIdleri.Where(i => !mevcutIdler.Contains(i)))
            hekim.Hizmetler.Add(new HekimHizmet { HizmetId = hizmetId });

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Hekim/HekimSil/5
    public async Task<IActionResult> HekimSil(int? id)
    {
        if (id == null) return NotFound();

        var hekim = await _context.Hekimler.FirstOrDefaultAsync(m => m.Id == id);
        if (hekim == null) return NotFound();

        return View(hekim);
    }

    // POST: Hekim/HekimSil/5
    [HttpPost, ActionName("HekimSil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HekimSilOnay(int id)
    {
        var hekim = await _context.Hekimler.FindAsync(id);
        if (hekim == null) return RedirectToAction(nameof(Index));

        // Randevusu olan hekim silinmesin
        if (await _context.Randevular.AnyAsync(r => r.HekimId == id))
        {
            TempData["Hata"] = "Bu hekimin randevuları olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        var kullaniciId = hekim.KullaniciId;
        _context.Hekimler.Remove(hekim);
        await _context.SaveChangesAsync();

        // Hekimin giriş hesabını da sil
        if (kullaniciId != null)
        {
            var kullanici = await _kullaniciYoneticisi.FindByIdAsync(kullaniciId);
            if (kullanici != null)
                await _kullaniciYoneticisi.DeleteAsync(kullanici);
        }
        return RedirectToAction(nameof(Index));
    }
}