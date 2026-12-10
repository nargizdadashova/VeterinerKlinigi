using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using VeterinerKlinigi.Dtolar;
using VeterinerKlinigi.Models;

[ApiController]
[Route("api/jeton")]
public class JetonApiController : ControllerBase
{
    private readonly UserManager<Kullanici> _kullaniciYoneticisi;
    private readonly SignInManager<Kullanici> _girisYoneticisi;
    private readonly SymmetricSecurityKey _imzaAnahtari;

    public JetonApiController(UserManager<Kullanici> kullaniciYoneticisi,
                              SignInManager<Kullanici> girisYoneticisi,
                              SymmetricSecurityKey imzaAnahtari)
    {
        _kullaniciYoneticisi = kullaniciYoneticisi;
        _girisYoneticisi = girisYoneticisi;
        _imzaAnahtari = imzaAnahtari;
    }

    // POST api/jeton  → e-posta + parola ile 8 saat geçerli jeton verir
    [HttpPost]
    public async Task<ActionResult> JetonAl(JetonIstegiDto istek)
    {
        var kullanici = await _kullaniciYoneticisi.FindByEmailAsync(istek.Eposta);
        if (kullanici == null)
            return Unauthorized(new { hata = "E-posta veya parola hatalı." });

        var sonuc = await _girisYoneticisi.CheckPasswordSignInAsync(kullanici, istek.Parola, lockoutOnFailure: false);
        if (!sonuc.Succeeded)
            return Unauthorized(new { hata = "E-posta veya parola hatalı." });

        var roller = await _kullaniciYoneticisi.GetRolesAsync(kullanici);
        var talepler = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, kullanici.Id),
            new(ClaimTypes.Name, kullanici.Email!)
        };
        talepler.AddRange(roller.Select(r => new Claim(ClaimTypes.Role, r)));

        var bitis = DateTime.UtcNow.AddHours(8);
        var tanimlayici = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(talepler),
            Expires = bitis,
            Issuer = "VeterinerKlinigi",
            Audience = "VeterinerKlinigiMcp",
            SigningCredentials = new SigningCredentials(_imzaAnahtari, SecurityAlgorithms.HmacSha256)
        };
        var jeton = new JsonWebTokenHandler().CreateToken(tanimlayici);

        return Ok(new { jeton, bitis });
    }
}