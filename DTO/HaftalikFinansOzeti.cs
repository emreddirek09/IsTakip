

namespace IsTakip.DTO;

public class HaftalikFinansOzetiDto
{
    public decimal ToplamGelir { get; set; }
    public decimal ToplamGider { get; set; }

    public decimal NetKar => ToplamGelir - ToplamGider;

    public decimal KarMarji => ToplamGelir == 0
        ? 0
        : Math.Round(NetKar / ToplamGelir * 100, 1);
}
