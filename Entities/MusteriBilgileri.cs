namespace IsTakip.Entities;

public class MusteriBilgileri
{
    public int Id { get; set; }

    public string MusteriAdı { get; set; } = string.Empty;

    public long  MusteriTelefon { get; set; } = 0;

    public string MusteriAdres { get; set; } = string.Empty;

    public ICollection<Gelir> Gelirler { get; set; }
        = new List<Gelir>();

    public MusteriHakkinda? MusteriHakkinda { get; set; }
}