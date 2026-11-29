using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models;

public class Hekim
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string AdSoyad { get; set; } = string.Empty;
    [StringLength(250)] public string? Uzmanliklar { get; set; }
    public string? KullaniciId { get; set; }
    public Kullanici? Kullanici { get; set; }
    public ICollection<HekimHizmet> Hizmetler { get; set; } = new List<HekimHizmet>();
    public ICollection<HekimMusaitlik> Musaitlikler { get; set; } = new List<HekimMusaitlik>();
}
