namespace IsTakip.Entities;

/// <summary>
/// Desteklenen bir arayüz dili.
/// Yeni dil eklemek yalnızca bu tabloya bir satır eklemekle yapılır; kod değişikliği gerekmez.
/// </summary>
public class Dil
{
    /// <summary>Dil kodu (örn. "tr-TR", "en-US", "fr-FR").</summary>
    public string Kod { get; set; } = string.Empty;

    /// <summary>Kullanıcıya gösterilen ad (örn. "Türkçe", "English", "Français").</summary>
    public string Ad { get; set; } = string.Empty;

    /// <summary>Seçim listesinde gösterilsin mi?</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Hiçbir tercih yoksa kullanılacak dil.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Liste sırası.</summary>
    public int Sira { get; set; }

    /// <summary>Sağdan sola yazılan diller için true (ar-SA, he-IL ...).</summary>
    public bool SagdanSola { get; set; }
}
