using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.GorunumModelleri;

public class HesapController : Controller
{
    private readonly UserManager<Kullanici> _kullaniciYoneticisi;
    private readonly SignInManager<Kullanici> _girisYoneticisi;

    public HesapController(UserManager<Kullanici> kullaniciYoneticisi,
                           SignInManager<Kullanici> girisYoneticisi)
    {
        _kullaniciYoneticisi = kullaniciYoneticisi;
        _girisYoneticisi = girisYoneticisi;
    }

    [HttpGet]
    public IActionResult KayitOl() => View(new KayitOlModeli());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> KayitOl(KayitOlModeli model)
    {
        if (!ModelState.IsValid) return View(model);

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
            return View(model);
        }

        // Kayıt olan herkes "Uye" (hayvan sahibi) olur
        await _kullaniciYoneticisi.AddToRoleAsync(kullanici, "Uye");
        await _girisYoneticisi.SignInAsync(kullanici, isPersistent: false);
        return RedirectToAction("Index", "EvcilHayvan");
    }

    [HttpGet]
    public IActionResult Giris(string? donusAdresi = null)
    {
        ViewData["DonusAdresi"] = donusAdresi;
        return View(new GirisModeli());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(GirisModeli model, string? donusAdresi = null)
    {
        if (!ModelState.IsValid) return View(model);

        // Kullanıcı adımız e-posta olduğu için ikisi de aynı
        var sonuc = await _girisYoneticisi.PasswordSignInAsync(
            model.Eposta, model.Parola, model.BeniHatirla, lockoutOnFailure: false);

        if (sonuc.Succeeded)
        {
            if (!string.IsNullOrEmpty(donusAdresi) && Url.IsLocalUrl(donusAdresi))
                return LocalRedirect(donusAdresi);
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "E-posta veya parola hatalı.");
        ViewData["DonusAdresi"] = donusAdresi;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CikisYap()
    {
        await _girisYoneticisi.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult ErisimEngellendi() => View();
}