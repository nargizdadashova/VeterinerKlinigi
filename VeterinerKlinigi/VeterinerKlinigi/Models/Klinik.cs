using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models;

public class Klinik
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Ad { get; set; } = string.Empty;
    [StringLength(250)] public string? Adres { get; set; }
    public TimeSpan AcilisSaati { get; set; }
    public TimeSpan KapanisSaati { get; set; }
}
