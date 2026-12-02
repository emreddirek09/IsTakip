
namespace IsTakip.Enum;

public static class MenuGetText
{

    public const string Dashboard = "⌂ Ana Sayfa";
    public const string Gelir = "₺ Gelir";
    public const string Gider = "− Gider";
    public const string Rapor = "▥ Rapor";
    public const string Bilgisayarim = "💻 Bilgisayarım";
    public const string Iletisim = "☎ İletişim";
    public const string Ayarlar = "⚙ Ayarlar";
    public const string Sistem = "🛠   Sistem Kontrol";
    public const string Cikis = "↪ Çıkış";
     
    public static List<Point> MenuLocations { get; } =
    Enumerable.Range(0, 9)
        .Select(i => new Point(0, 15 + (i * 55)))
        .ToList();
}

