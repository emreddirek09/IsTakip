namespace IsTakip.Context;
 
public enum VeritabaniSaglayici
{
    SqlServer = 0,
    Sqlite = 1
} 
public static class VeritabaniAyarlari
{
     public const string SaglayiciAnahtari = "ISTAKIP_DB_PROVIDER";

    /// <summary>Kullanıcıya ait veri klasörü: %LOCALAPPDATA%\IsTakip</summary>
    public static string Klasor { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "IsTakip");

    public const string DosyaAdi = "IsTakip.db";
     
    public static string DosyaYolu { get; } = Path.Combine(Klasor, DosyaAdi);

    public static VeritabaniSaglayici Saglayici { get; private set; } = VeritabaniSaglayici.SqlServer;

    public static bool SqliteMi => Saglayici == VeritabaniSaglayici.Sqlite;

    public static void Ayarla(VeritabaniSaglayici saglayici)
    {
        Saglayici = saglayici;
    }
}
