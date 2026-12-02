using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.GorunumModelleri;

[Authorize(Roles = "Uye")]
public class EvcilHayvanController : Controller
{
    private readonly UygulamaDbContext _context;

    public EvcilHayvanController(UygulamaDbContext context)
    {
        _context = context;
    }

    // Giriş yapan kullanıcının Id'si (çerezdeki kimlikten gelir, kullanıcı değiştiremez)
    private string GirisYapanId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // BÜTÜN sorgular buradan geçer: sadece kendi hayvanları
    private IQueryable<EvcilHayvan> BenimHayvanlarim =>
        _context.EvcilHayvanlar.Where(h => h.SahipId == GirisYapanId);

    // GET: EvcilHayvan
    public async Task<IActionResult> Index()
    {
        return View(await BenimHayvanlarim.OrderBy(h => h.Ad).ToListAsync());
    }

    // GET: EvcilHayvan/HayvanDetay/5
    public async Task<IActionResult> HayvanDetay(int? id)
    {
        if (id == null) return NotFound();

        var hayvan = await BenimHayvanlarim
            .Include(h => h.Asilar)
            .FirstOrDefaultAsync(h => h.Id == id);
        if (hayvan == null) return NotFound();   // başkasının hayvanı da buraya düşer

        return View(hayvan);
    }

    // GET: EvcilHayvan/HayvanEkle
    public IActionResult HayvanEkle() => View(new HayvanFormModeli());

    // POST: EvcilHayvan/HayvanEkle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HayvanEkle(HayvanFormModeli model)
    {
        if (model.DogumTarihi > DateTime.Today)
            ModelState.AddModelError(nameof(model.DogumTarihi), "Doğum tarihi gelecekte olamaz.");

        if (!ModelState.IsValid) return View(model);

        var hayvan = new EvcilHayvan
        {
            SahipId = GirisYapanId,              // sahibi SUNUCU belirler
            Ad = model.Ad,
            Tur = model.Tur,
            Irk = model.Irk,
            DogumTarihi = model.DogumTarihi!.Value,
            Kilo = model.Kilo!.Value
        };
        _context.EvcilHayvanlar.Add(hayvan);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: EvcilHayvan/HayvanDuzenle/5
    public async Task<IActionResult> HayvanDuzenle(int? id)
    {
        if (id == null) return NotFound();

        var hayvan = await BenimHayvanlarim.FirstOrDefaultAsync(h => h.Id == id);
        if (hayvan == null) return NotFound();

        return View(new HayvanFormModeli
        {
            Id = hayvan.Id,
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo
        });
    }

    // POST: EvcilHayvan/HayvanDuzenle/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HayvanDuzenle(int id, HayvanFormModeli model)
    {
        if (id != model.Id) return NotFound();

        if (model.DogumTarihi > DateTime.Today)
            ModelState.AddModelError(nameof(model.DogumTarihi), "Doğum tarihi gelecekte olamaz.");

        if (!ModelState.IsValid) return View(model);

        var hayvan = await BenimHayvanlarim.FirstOrDefaultAsync(h => h.Id == id);
        if (hayvan == null) return NotFound();

        hayvan.Ad = model.Ad;
        hayvan.Tur = model.Tur;
        hayvan.Irk = model.Irk;
        hayvan.DogumTarihi = model.DogumTarihi!.Value;
        hayvan.Kilo = model.Kilo!.Value;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: EvcilHayvan/HayvanSil/5
    public async Task<IActionResult> HayvanSil(int? id)
    {
        if (id == null) return NotFound();

        var hayvan = await BenimHayvanlarim.FirstOrDefaultAsync(h => h.Id == id);
        if (hayvan == null) return NotFound();

        return View(hayvan);
    }

    // POST: EvcilHayvan/HayvanSil/5
    [HttpPost, ActionName("HayvanSil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HayvanSilOnay(int id)
    {
        var hayvan = await BenimHayvanlarim.FirstOrDefaultAsync(h => h.Id == id);
        if (hayvan != null)
        {
            _context.EvcilHayvanlar.Remove(hayvan);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}