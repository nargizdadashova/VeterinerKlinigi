using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models.GorunumModelleri;

public class AsiFormModeli
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }

    [Display(Name = "Aşı Adı")]
    [Required(ErrorMessage = "Aşı adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Aşı adı en fazla 100 karakter olabilir.")]
    public string AsiAdi { get; set; } = string.Empty;

    [Display(Name = "Yapıldığı Tarih")]
    [Required(ErrorMessage = "Yapıldığı tarih zorunludur.")]
    [DataType(DataType.Date)]
    public DateTime? YapilmaTarihi { get; set; }

    [Display(Name = "Sonraki Doz Tarihi")]
    [DataType(DataType.Date)]
    public DateTime? SonrakiDozTarihi { get; set; }
}