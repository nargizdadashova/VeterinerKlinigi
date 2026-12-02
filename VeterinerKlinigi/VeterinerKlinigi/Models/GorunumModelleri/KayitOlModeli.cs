using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models.GorunumModelleri;

public class KayitOlModeli
{
    [Display(Name = "Ad Soyad")]
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    public string AdSoyad { get; set; } = string.Empty;

    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Eposta { get; set; } = string.Empty;

    [Display(Name = "Parola")]
    [Required(ErrorMessage = "Parola zorunludur.")]
    [MinLength(3, ErrorMessage = "Parola en az 3 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    public string Parola { get; set; } = string.Empty;

    [Display(Name = "Parola (Tekrar)")]
    [Required(ErrorMessage = "Parola tekrarı zorunludur.")]
    [Compare("Parola", ErrorMessage = "Parolalar uyuşmuyor.")]
    [DataType(DataType.Password)]
    public string ParolaTekrar { get; set; } = string.Empty;
}