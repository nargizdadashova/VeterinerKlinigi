using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models;

public class AsiKaydi
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public EvcilHayvan EvcilHayvan { get; set; } = null!;
    [Required, StringLength(100)] public string AsiAdi { get; set; } = string.Empty;
    public DateTime YapilmaTarihi { get; set; }
    public DateTime? SonrakiDozTarihi { get; set; }
}
