using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models;

public class Hizmet
{
    public int Id { get; set; }

    [Display(Name = "Hizmet Adı")]
    [Required(ErrorMessage = "Hizmet adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Hizmet adı en fazla 100 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;

    [Display(Name = "Süre (dakika)")]
    [Range(5, 480, ErrorMessage = "Süre 5 ile 480 dakika arasında olmalıdır.")]
    public int SureDakika { get; set; }

    [Display(Name = "Ücret")]
    [Range(0, 100000, ErrorMessage = "Ücret 0 ile 100.000 arasında olmalıdır.")]
    public decimal Ucret { get; set; }
    public ICollection<HekimHizmet> Hekimler { get; set; } = new List<HekimHizmet>();
}