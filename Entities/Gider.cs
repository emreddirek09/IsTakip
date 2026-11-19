
namespace IsTakip.Entities;

public class Gider
{
    public int GiderId { get; set; }
    public int GiderKategoriId { get; set; }
    public string GiderAciklama { get; set; } = string.Empty;
    public int OdemeTipiId { get; set; }
    public decimal Miktar { get; set; }
    public DateTime Tarih { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}