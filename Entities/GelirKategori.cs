 
namespace IsTakip.Entities;

public class GelirKategori
{
    public int GelirKategoriId { get; set; }

    public string GelirTuru { get; set; } = string.Empty;

    /// <summary>Kategori aktif mi? Pasif kategoriler yeni kayıtlarda seçilemez.</summary>
    public bool IsActive { get; set; } = true;
}
