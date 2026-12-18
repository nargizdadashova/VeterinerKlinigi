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

    // Giriş yapan kullanıcının Id'si 
    private string GirisYapanId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    //  sadece kendi hayvanlarıyla işlem yapılır
    private IQueryable<EvcilHayvan> BenimHayvanlarim =>
        _context.EvcilHayvanlar.Where(h => h.SahipId == GirisYapanId);

    // EvcilHayvanlar sayfası
    public async Task<IActionResult> Index()
    {
        return View(await BenimHayvanlarim.OrderBy(h => h.Ad).ToListAsync());
    }

    //hayvan detayları
    public async Task<IActionResult> HayvanDetay(int? id)
    {
        if (id == null) return NotFound();

        var hayvan = await BenimHayvanlarim
            .Include(h => h.Asilar)
            .FirstOrDefaultAsync(h => h.Id == id);
        if (hayvan == null) return NotFound();   

        return View(hayvan);
    }

    // 
    public IActionResult HayvanEkle() => View(new HayvanFormModeli());

    // hayvan ekleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HayvanEkle(HayvanFormModeli model)
    {
        if (model.DogumTarihi > DateTime.Today)
            ModelState.AddModelError(nameof(model.DogumTarihi), "Doğum tarihi gelecekte olamaz.");

        if (!ModelState.IsValid) return View(model);

        var hayvan = new EvcilHayvan
        {
            SahipId = GirisYapanId,              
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

    // hayvan duzenleme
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

    
    public async Task<IActionResult> HayvanSil(int? id)
    {
        if (id == null) return NotFound();

        var hayvan = await BenimHayvanlarim.FirstOrDefaultAsync(h => h.Id == id);
        if (hayvan == null) return NotFound();

        return View(hayvan);
    }

    // hayvan silme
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