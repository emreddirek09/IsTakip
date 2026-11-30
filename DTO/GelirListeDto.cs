namespace IsTakip.DTO;

public class GelirListeDto
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; }
    public string MusteriAdi { get; set; } = string.Empty;
    public string MusteriTelefon { get; set; } = string.Empty;
    public int? GelirTuruId { get; set; }
    public string GelirTuru { get; set; } = string.Empty;
    public string YapilanIslem { get; set; } = string.Empty;
    public int? OdemeYontemiId { get; set; }
    public string OdemeYontemi { get; set; } = string.Empty;
    public string Plaka { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public int UserId { get; set; }
}