using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models;

public class EvcilHayvan
{
    public int Id { get; set; }
    [Required] public string SahipId { get; set; } = string.Empty;
    public Kullanici Sahip { get; set; } = null!;
    [Required, StringLength(50)] public string Ad { get; set; } = string.Empty;
    [Required, StringLength(50)] public string Tur { get; set; } = string.Empty;
    [StringLength(50)] public string? Irk { get; set; }
    public DateTime DogumTarihi { get; set; }
    [Range(0.01, 500)] public decimal Kilo { get; set; }
    public string? FotografYolu { get; set; }
    public ICollection<AsiKaydi> Asilar { get; set; } = new List<AsiKaydi>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
