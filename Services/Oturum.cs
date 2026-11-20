namespace IsTakip.Services;

public static class Oturum
{
    public static string? KullaniciAdi { get; private set; }

    public static string? RolAdi { get; private set; }

    public static bool GirisYapildi => !string.IsNullOrWhiteSpace(KullaniciAdi);

    public static void Baslat(string kullaniciAdi, string? rolAdi = null)
    {
        KullaniciAdi = kullaniciAdi?.Trim();
        RolAdi = string.IsNullOrWhiteSpace(rolAdi) ? null : rolAdi.Trim();
    }
    public static void Bitir()
    {
        KullaniciAdi = null;
        RolAdi = null;
        KullaniciId = 0;    
    }

    public static string GorunenAd => KullaniciAdi ?? string.Empty;
    public static int KullaniciId { get; set; } = 0;
}
