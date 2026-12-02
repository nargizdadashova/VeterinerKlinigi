using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models.GorunumModelleri;

public class HekimDuzenleModeli
{
    public int Id { get; set; }

    [Display(Name = "Ad Soyad")]
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    public string AdSoyad { get; set; } = string.Empty;

    [Display(Name = "Uzmanlık Alanları")]
    [StringLength(250, ErrorMessage = "Uzmanlık alanları en fazla 250 karakter olabilir.")]
    public string? Uzmanliklar { get; set; }

    public List<int> SecilenHizmetIdleri { get; set; } = new();
}