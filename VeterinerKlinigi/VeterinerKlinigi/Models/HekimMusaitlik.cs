namespace VeterinerKlinigi.Models;

public class HekimMusaitlik
{
    public int Id { get; set; }
    public int HekimId { get; set; }
    public Hekim Hekim { get; set; } = null!;
    public DayOfWeek Gun { get; set; }
    public TimeSpan BaslangicSaati { get; set; }
    public TimeSpan BitisSaati { get; set; }
}
