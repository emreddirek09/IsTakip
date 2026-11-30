namespace IsTakip.Entities;

/// <summary>
/// Gelir türü (eski adı: Araç Tipi).
/// Gelir kayıtlarında "ne tür bir gelir" olduğunu belirtir.
/// </summary>
public class GelirTuru
{
    public int GelirTuruId { get; set; }

    public string GelirTuruName { get; set; } = string.Empty;
}
