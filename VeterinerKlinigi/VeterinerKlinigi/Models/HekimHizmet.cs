namespace VeterinerKlinigi.Models;

public class HekimHizmet
{
    public int HekimId { get; set; }
    public Hekim Hekim { get; set; } = null!;
    public int HizmetId { get; set; }
    public Hizmet Hizmet { get; set; } = null!;
}
