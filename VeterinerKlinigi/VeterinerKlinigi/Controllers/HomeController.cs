using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinigi.Controllers
{
    public class HomeController : Controller
    {
        // HomeController.cs içine _context tanımlı değilse constructor'dan alın:
        private readonly UygulamaDbContext _context;

        public HomeController(UygulamaDbContext context)
        {
            _context = context;
        }

        // Herkese açık hekim vitrini
        public async Task<IActionResult> Hekimler()
        {
            var hekimler = await _context.Hekimler
                .Include(h => h.Hizmetler).ThenInclude(x => x.Hizmet)
                .ToListAsync();
            return View(hekimler);
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
