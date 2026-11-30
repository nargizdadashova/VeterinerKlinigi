using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public static class DataSeeding
{
    
    public const string AdminEposta = "123456789@sakarya.edu.tr";
    public const string AdminParola = "sau";

    public static async Task BaslatAsync(IServiceProvider servisler)
    {
        var baglam = servisler.GetRequiredService<UygulamaDbContext>();
        await baglam.Database.MigrateAsync();   

      
        var rolYoneticisi = servisler.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var rolAdi in new[] { "Admin", "Veteriner", "Uye" })
        {
            if (!await rolYoneticisi.RoleExistsAsync(rolAdi))
                await rolYoneticisi.CreateAsync(new IdentityRole(rolAdi));
        }

      
        var kullaniciYoneticisi = servisler.GetRequiredService<UserManager<Kullanici>>();
        var admin = await kullaniciYoneticisi.FindByEmailAsync(AdminEposta);
        if (admin == null)
        {
            admin = new Kullanici
            {
                UserName = AdminEposta,
                Email = AdminEposta,
                EmailConfirmed = true,
                AdSoyad = "Sistem Yöneticisi"
            };
            var sonuc = await kullaniciYoneticisi.CreateAsync(admin, AdminParola);
            if (sonuc.Succeeded)
                await kullaniciYoneticisi.AddToRoleAsync(admin, "Admin");
        }

        
        if (!await baglam.Klinikler.AnyAsync())
        {
            baglam.Klinikler.Add(new Klinik
            {
                Ad = "Veteriner Kliniği",
                Adres = "Sakarya",
                AcilisSaati = new TimeSpan(9, 0, 0),
                KapanisSaati = new TimeSpan(18, 0, 0)
            });
        }

       
        if (!await baglam.Hizmetler.AnyAsync())
        {
            baglam.Hizmetler.AddRange(
                new Hizmet { Ad = "Muayene", SureDakika = 30, Ucret = 500 },
                new Hizmet { Ad = "Aşı", SureDakika = 15, Ucret = 350 },
                new Hizmet { Ad = "Kısırlaştırma", SureDakika = 90, Ucret = 3500 },
                 new Hizmet { Ad = "Acil Müdahele", SureDakika = 40, Ucret = 500 },
                new Hizmet { Ad = "Diş Temizliği", SureDakika = 45, Ucret = 1500 },
                new Hizmet { Ad = "Tıraş ve Bakım", SureDakika = 60, Ucret = 700 });
        }
        await baglam.SaveChangesAsync();
    }
}