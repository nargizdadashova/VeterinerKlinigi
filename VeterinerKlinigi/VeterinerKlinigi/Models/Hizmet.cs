using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models;

public class Hizmet
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Ad { get; set; } = string.Empty;
    [Range(5, 480)] public int SureDakika { get; set; }
    [Range(0, 100000)] public decimal Ucret { get; set; }
    public ICollection<HekimHizmet> Hekimler { get; set; } = new List<HekimHizmet>();
}
