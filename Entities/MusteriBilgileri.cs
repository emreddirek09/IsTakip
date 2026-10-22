namespace IsTakip.Entities;

public class MusteriBilgileri
{
    public int MusteriBilgileriId { get; set; }

    public string MusteriAdı { get; set; } = string.Empty;

    public string MusteriTelefon { get; set; } = string.Empty;

    public string MusteriAdres { get; set; } = string.Empty;

    public ICollection<Gelir> Gelirler { get; set; }
        = new List<Gelir>();

    public ICollection<MusteriHakkinda> MusteriHakkindalar { get; set; }
        = new List<MusteriHakkinda>();
}