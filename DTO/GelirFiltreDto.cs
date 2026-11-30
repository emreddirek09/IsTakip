

namespace IsTakip.DTO;

public class GelirFiltreDto
{
    public int sayfaNumarasi { get; set; } = 1;
    public int sayfaBasinaKayit { get; set; } = 10;
    public string MusteriAdi { get; set; } = string.Empty;
    public int? GelirTuru { get; set; } = null;
    public int? OdemeYontemi { get; set; } = null;
    public string OdemeYontemiAd { get; set; } = string.Empty;
    public string YapilanIslem { get; set; } = string.Empty;
    public string Plaka { get; set; } = string.Empty;
}