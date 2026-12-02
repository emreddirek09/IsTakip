namespace IsTakip.Entities;

/// <summary>
/// Arayüz metinlerinin dil bazlı çevirisi.
/// <see cref="Anahtar"/> alanı Türkçe kaynak metindir; arayüzdeki metin bu anahtarla eşleştirilir.
/// </summary>
public class Ceviri
{
    /// <summary>Türkçe kaynak metin (örn. "Ayarlar", "Giriş yap").</summary>
    public string Anahtar { get; set; } = string.Empty;

    /// <summary>Dil kodu (bkz. <see cref="Dil.Kod"/>).</summary>
    public string DilKodu { get; set; } = string.Empty;

    /// <summary>Seçili dildeki karşılığı. Boş bırakılırsa anahtar kullanılır.</summary>
    public string Metin { get; set; } = string.Empty;

    public DateTime GuncellenmeTarihi { get; set; } = DateTime.Now;
}
