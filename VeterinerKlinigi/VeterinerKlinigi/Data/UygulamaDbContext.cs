using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public class UygulamaDbContext : IdentityDbContext<Kullanici>
{
    public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options) { }

    public DbSet<Klinik> Klinikler => Set<Klinik>();
    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
    public DbSet<Hekim> Hekimler => Set<Hekim>();
    public DbSet<HekimHizmet> HekimHizmetleri => Set<HekimHizmet>();
    public DbSet<HekimMusaitlik> HekimMusaitlikleri => Set<HekimMusaitlik>();
    public DbSet<EvcilHayvan> EvcilHayvanlar => Set<EvcilHayvan>();
    public DbSet<AsiKaydi> AsiKayitlari => Set<AsiKaydi>();
    public DbSet<Randevu> Randevular => Set<Randevu>();

    protected override void ConfigureConventions(ModelConfigurationBuilder yapilandirma)
    {
        yapilandirma.Properties<DateTime>().HaveColumnType("timestamp without time zone");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<HekimHizmet>().HasKey(x => new { x.HekimId, x.HizmetId });

        modelBuilder.Entity<Hizmet>().Property(x => x.Ucret).HasPrecision(10, 2);
        modelBuilder.Entity<Randevu>().Property(x => x.Ucret).HasPrecision(10, 2);
        modelBuilder.Entity<EvcilHayvan>().Property(x => x.Kilo).HasPrecision(6, 2);

        modelBuilder.Entity<Randevu>().HasOne(x => x.Hekim).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Randevu>().HasOne(x => x.Hizmet).WithMany().OnDelete(DeleteBehavior.Restrict);
    }
}
