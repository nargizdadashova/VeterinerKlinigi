using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models.GorunumModelleri;

public class HekimOlusturModeli 
{
    [Display(Name = "Ad Soyad")]
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100)]
    public string AdSoyad { get; set; } = string.Empty;

    [Display(Name = "Uzmanlık Alanları")]
    [StringLength(250)]
    public string? Uzmanliklar { get; set; }

    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    public string Eposta { get; set; } = string.Empty;

    [Display(Name = "Parola")]
    [Required(ErrorMessage = "Parola zorunludur.")]
    [MinLength(3, ErrorMessage = "Parola en az 3 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    public string Parola { get; set; } = string.Empty;

    public List<int> SecilenHizmetIdleri { get; set; } = new();
}
