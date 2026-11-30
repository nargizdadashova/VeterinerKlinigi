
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

    // GET: HIZMET
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Hizmetler.ToListAsync());
    }

    // GET: HIZMET/HizmetDetayi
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

    // GET: HIZMET/HizmetEkle
    public IActionResult HizmetEkle()
    {
        return View();
    }

    // POST: HIZMET/HizmetEkle
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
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

    // GET: HIZMET/HizmetDuzenle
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

    // POST: HIZMET/HizmetDuzenle
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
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

    // GET: HIZMET/HizmetSil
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

    // POST: HIZMET/HizmetSil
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
