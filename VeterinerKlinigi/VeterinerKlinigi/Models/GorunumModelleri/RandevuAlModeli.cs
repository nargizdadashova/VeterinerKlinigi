using System.ComponentModel.DataAnnotations;
using VeterinerKlinigi.Servisler;

namespace VeterinerKlinigi.Models.GorunumModelleri;

public class RandevuAlModeli
{
    [Display(Name = "Evcil Hayvan")]
    [Required(ErrorMessage = "Lütfen bir evcil hayvan seçiniz.")]
    public int? EvcilHayvanId { get; set; }

    [Display(Name = "Hizmet")]
    [Required(ErrorMessage = "Lütfen bir hizmet seçiniz.")]
    public int? HizmetId { get; set; }

    [Display(Name = "Tarih")]
    [Required(ErrorMessage = "Lütfen bir tarih seçiniz.")]
    [DataType(DataType.Date)]
    public DateTime? Tarih { get; set; }

    public List<UygunSaat>? UygunSaatler { get; set; }
}