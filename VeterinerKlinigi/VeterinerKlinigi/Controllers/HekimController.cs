
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
[Authorize(Roles ="Admin")]

public class HekimController : Controller
{
    private readonly UygulamaDbContext _context;
    private readonly UserManager<Kullanici> _kullaniciYoneticisi; 

    public HekimController(UygulamaDbContext context,UserManager<Kullanici> kullaniciYoneticisi)
    {
        _context = context;
        _kullaniciYoneticisi=kullaniciYoneticisi;
    }

    private async Task HizmetleriYukle()
    {
        ViewBag.Hizmetler = await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
    }

    // GET: HEKIM
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Hekimler.ToListAsync());
    }

    // GET: HEKIM/HekimDetay
    public async Task<IActionResult> HekimDetay(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hekim = await _context.Hekimler
            .FirstOrDefaultAsync(m => m.Id == id);
        if (hekim == null)
        {
            return NotFound();
        }

        return View(hekim);
    }

    // GET: HEKIM/HekimEkle
    public IActionResult HekimEkle()
    {
        return View();
    }

    // POST: HEKIM/HekimEkle
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HekimEkle ([Bind("Id,AdSoyad,Uzmanliklar,,Kullanici,Hizmetler,Musaitlikler")] Hekim hekim)
    {
        if (ModelState.IsValid)
        {
            _context.Add(hekim);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(hekim);
    }

    // GET: HEKIM/HekimDuzenle
    public async Task<IActionResult> HekimDuzenle(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hekim = await _context.Hekimler.FindAsync(id);
        if (hekim == null)
        {
            return NotFound();
        }
        return View(hekim);
    }

    // POST: HEKIM/HekimDuzenle
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HekimDuzenle(int? id, [Bind("Id,AdSoyad,Uzmanliklar,Kullanici,Hizmetler,Musaitlikler")] Hekim hekim)
    {
        if (id != hekim.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(hekim);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HekimExists(hekim.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(hekim);
    }

    // GET: HEKIM/HekimSil
    public async Task<IActionResult> HekimSil(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hekim = await _context.Hekimler
            .FirstOrDefaultAsync(m => m.Id == id);
        if (hekim == null)
        {
            return NotFound();
        }

        return View(hekim);
    }

    // POST: HEKIM/HekimSil
    [HttpPost, ActionName("HekimSil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var hekim = await _context.Hekimler.FindAsync(id);
        if (hekim != null)
        {
            _context.Hekimler.Remove(hekim);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool HekimExists(int? id)
    {
        return _context.Hekimler.Any(e => e.Id == id);
    }
}
