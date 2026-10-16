using IsTakip.DTO.Base;

namespace IsTakip.DTO; // DTO (Data Transfer Object)

public class GelirDto : BaseDto
{
    public int MusteriId { get; set; }
    public decimal Tutar { get; set; }
    public string AracTürü { get; set; } = string.Empty;
    public string YapılanIslem { get; set; } = string.Empty;
    public string OdemeYöntemi { get; set; } = string.Empty;
    public string MusteriAdı { get; set; } = string.Empty;
    public string MusteriTelefon { get; set; } = string.Empty;
    public string Plaka { get; set; } = string.Empty;
    public string MusteriHakkinda { get; set; } = string.Empty;
    public string MusteriAdres { get; set; } = string.Empty;
}
