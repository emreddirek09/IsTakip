namespace IsTakip.Entities;

public class Gelir
{
    public int GelirId { get; set; }

    public decimal Tutar { get; set; }

    public int GelirTuruId { get; set; } = 0;

    public string YapılanIslem { get; set; } = string.Empty;

    public int OdemeYöntemiId { get; set; } = 0;

    public string Plaka { get; set; } = string.Empty;

    public DateTime Tarih { get; set; }

    public int MusteriId { get; set; }

    public MusteriBilgileri Musteri { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
