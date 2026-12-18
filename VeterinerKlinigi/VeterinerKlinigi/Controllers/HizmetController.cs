
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Data;
using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "Admin")]
public class HizmetController : Controller
{
    private readonly UygulamaDbContext _context;

    public HizmetController(UygulamaDbContext context)
    {
        _context = context;
    }

    // hizmet sayfası
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Hizmetler.ToListAsync());
    }

    // hizmet  detayları
    public async Task<IActionResult> HizmetDetayi(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hizmet = await _context.Hizmetler
            .FirstOrDefaultAsync(m => m.Id == id);
        if (hizmet == null)
        {
            return NotFound();
        }

        return View(hizmet);
    }

    
    public IActionResult HizmetEkle()
    {
        return View();
    }

    // hizmet ekleme
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HizmetEkle([Bind("Id,Ad,SureDakika,Ucret,Hekimler")] Hizmet hizmet)
    {
        if (ModelState.IsValid)
        {
            _context.Add(hizmet);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(hizmet);
    }

 
    public async Task<IActionResult> HizmetDuzenle(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hizmet = await _context.Hizmetler.FindAsync(id);
        if (hizmet == null)
        {
            return NotFound();
        }
        return View(hizmet);
    }

   // hizmeyt düzenleme

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HizmetDuzenle(int? id, [Bind("Id,Ad,SureDakika,Ucret,Hekimler")] Hizmet hizmet)
    {
        if (id != hizmet.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(hizmet);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HizmetExists(hizmet.Id))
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
        return View(hizmet);
    }

    public async Task<IActionResult> HizmetSil(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hizmet = await _context.Hizmetler
            .FirstOrDefaultAsync(m => m.Id == id);
        if (hizmet == null)
        {
            return NotFound();
        }

        return View(hizmet);
    }

    // hizmet silme
    [HttpPost, ActionName("HizmetSil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var hizmet = await _context.Hizmetler.FindAsync(id);
        if (hizmet != null)
        {
            _context.Hizmetler.Remove(hizmet);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool HizmetExists(int? id)
    {
        return _context.Hizmetler.Any(e => e.Id == id);
    }
}
