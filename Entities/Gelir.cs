namespace IsTakip.Entities;

public class Gelir
{
    public int Id { get; set; }
    public decimal Tutar { get; set; }
    public string AracTürü { get; set; } = string.Empty;
    public string YapılanIslem { get; set; } = string.Empty;
    public string OdemeYöntemi { get; set; } = string.Empty;
    public string MusteriAdı { get; set; } = string.Empty;
    public string Plaka { get; set; } = string.Empty;
    public string MusteriHakkinda { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
}
