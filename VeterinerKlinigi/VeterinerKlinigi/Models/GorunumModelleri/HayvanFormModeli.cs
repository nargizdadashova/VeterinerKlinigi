using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models.GorunumModelleri;

public class HayvanFormModeli
{
    public int Id { get; set; }

    [Display(Name = "Adı")]
    [Required(ErrorMessage = "Hayvanın adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;

    [Display(Name = "Türü")]
    [Required(ErrorMessage = "Tür zorunludur.")]
    [StringLength(50, ErrorMessage = "Tür en fazla 50 karakter olabilir.")]
    public string Tur { get; set; } = string.Empty;

    [Display(Name = "Irkı")]
    [StringLength(50, ErrorMessage = "Irk en fazla 50 karakter olabilir.")]
    public string? Irk { get; set; }

    [Display(Name = "Doğum Tarihi")]
    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    [DataType(DataType.Date)]
    public DateTime? DogumTarihi { get; set; }

    [Display(Name = "Kilo (kg)")]
    [Required(ErrorMessage = "Kilo zorunludur.")]
    [Range(0.01, 500, ErrorMessage = "Kilo 0,01 ile 500 arasında olmalıdır.")]
    public decimal? Kilo { get; set; }
}