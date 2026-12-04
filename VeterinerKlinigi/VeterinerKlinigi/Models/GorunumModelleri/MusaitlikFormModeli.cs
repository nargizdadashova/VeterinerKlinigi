using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models.GorunumModelleri;

public class MusaitlikFormModeli
{
    public int HekimId { get; set; }

    [Display(Name = "Gün")]
    public DayOfWeek Gun { get; set; } = DayOfWeek.Monday;

    [Display(Name = "Başlangıç Saati")]
    [Required(ErrorMessage = "Başlangıç saati zorunludur.")]
    public TimeSpan? BaslangicSaati { get; set; }

    [Display(Name = "Bitiş Saati")]
    [Required(ErrorMessage = "Bitiş saati zorunludur.")]
    public TimeSpan? BitisSaati { get; set; }
}
