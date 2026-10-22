namespace IsTakip.Entities;

public class MusteriHakkinda
{
    public int MusteriHakkindaId { get; set; }

    public string MusteriHakkindaBilgi { get; set; } = string.Empty;

    public int MusteriId { get; set; }

    public MusteriBilgileri Musteri { get; set; } = null!;
}