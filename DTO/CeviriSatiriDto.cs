namespace IsTakip.DTO;

/// <summary>
/// Çeviri yönetimi ekranındaki tek satır: Türkçe kaynak metin ve dil bazlı karşılıklar.
/// </summary>
public sealed class CeviriSatiriDto
{
    public string Anahtar { get; set; } = string.Empty;

    /// <summary>Dil kodu → metin. Eksik dil için kayıt yoktur veya değeri boştur.</summary>
    public Dictionary<string, string> Metinler { get; } = new(StringComparer.OrdinalIgnoreCase);

    public DateTime? SonGuncelleme { get; set; }

    public string Metin(string dilKodu)
    {
        return Metinler.TryGetValue(dilKodu, out var metin) ? metin : string.Empty;
    }

    /// <summary>Belirtilen dilde karşılık var mı?</summary>
    public bool DoluMu(string dilKodu)
    {
        return !string.IsNullOrWhiteSpace(Metin(dilKodu));
    }
}
