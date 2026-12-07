using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models.GorunumModelleri;

public class MuayeneNotuModeli
{
    public int Id { get; set; }

    [Display(Name = "Muayene Notu")]
    [Required(ErrorMessage = "Muayene notu zorunludur.")]
    [StringLength(2000, ErrorMessage = "Muayene notu en fazla 2000 karakter olabilir.")]
    public string Not { get; set; } = string.Empty;
}