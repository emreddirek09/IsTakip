 
namespace IsTakip.Entities;

public class GiderKategori
{
    public int GiderKategoriId { get; set; }
    public string GiderTuru { get; set; } = string.Empty;
    /// <summary>Kategori aktif mi? Pasif kategoriler yeni kayıtlarda seçilemez.</summary>
    public bool IsActive { get; set; } = true;
}
