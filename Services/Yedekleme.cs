using System.Globalization;
using IsTakip.Context;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Serilog;

namespace IsTakip.Services;

/// <summary>Bir yedek dosyasının özet bilgisi.</summary>
public sealed record YedekDosyasi(string DosyaYolu, long Boyut, DateTime Zaman)
{
    public string Ad => Path.GetFileName(DosyaYolu);
}

/// <summary>Yedekleme işleminin sonucu.</summary>
public sealed record YedekSonucu(bool Basarili, bool Yapildi, string Mesaj, string? DosyaYolu)
{
    public static YedekSonucu Atlandi(string mesaj) => new(true, false, mesaj, null);

    public static YedekSonucu Tamam(string mesaj, string dosyaYolu) => new(true, true, mesaj, dosyaYolu);

    public static YedekSonucu Hata(string mesaj) => new(false, false, mesaj, null);
}

/// <summary>
/// Haftalık otomatik yedekleme.
///
/// Tasarım:
/// - Yedekler <c>%LOCALAPPDATA%\IsTakip\Backups</c> altında tutulur (Logs klasörüyle aynı kök).
/// - Dosya adı: <c>auto-backup-yyyyMMdd-HHmmss.bak</c> (SQL Server) veya <c>.db</c> (SQLite).
/// - "Haftalık" kontrolü klasördeki en yeni yedeğin tarihine bakılarak yapılır; ayrı bir
///   durum tablosu yok. Böylece kullanıcı yedekleri sildiğinde sistem bunu fark eder.
/// - Uygulama bir haftadır açılmadıysa yedek, uygulamanın açıldığı ilk anda alınır.
///   Windows Görev Zamanlayıcısı gibi çalışmaz; uygulama kapalıyken yedek alınmaz.
/// </summary>
public static class Yedekleme
{
    /// <summary>Yedek dosyalarının ad ön eki. Temizlik yalnızca bu öneki taşıyan dosyalara dokunur.</summary>
    public const string DosyaOnEki = "auto-backup-";

    private const string ZamanBicimi = "yyyyMMdd-HHmmss";  
    private const string KlasorAyarAnahtari = DbConfiguration.EnvYedekKlasoru;
    private const string EtkinAyarAnahtari = DbConfiguration.EnvYedekEtkin;

    /// <summary>İki otomatik yedek arasındaki en kısa süre.</summary>
    public static readonly TimeSpan Aralik = TimeSpan.FromDays(7);

    /// <summary>Saklanan en yeni yedek sayısı. Fazlası silinir.</summary>
    public const int SaklananYedekSayisi = 12;

    // Aynı anda iki yedek başlatılmasını engeller (açılış + manuel buton).
    private static readonly SemaphoreSlim Kilit = new(1, 1);

    /// <summary>
    /// Yedek klasörü. <c>.env</c> içinde <c>ISTAKIP_BACKUP_FOLDER</c> verilmişse
    /// o kullanılır; yoksa <c>%LOCALAPPDATA%\IsTakip\Backups</c>.
    /// </summary>
    public static string Klasor
    {
        get
        {
            string? ozel = DbConfiguration.GetDeger(KlasorAyarAnahtari);

            return string.IsNullOrWhiteSpace(ozel)
                ? Path.Combine(VeritabaniAyarlari.Klasor, "Backups")
                : Environment.ExpandEnvironmentVariables(ozel.Trim());
        }
    }

    public static bool Etkin
    {
        get
        {
            string? deger = DbConfiguration.GetDeger(EtkinAyarAnahtari);

            return deger is null || !bool.TryParse(deger, out bool etkin) || etkin;
        }
    }

    /// <summary>Veritabanı sağlayıcısına göre yedek dosyasının uzantısı.</summary>
    public static string Uzanti => VeritabaniAyarlari.SqliteMi ? ".db" : ".bak";

    /// <summary>Klasördeki yedekler, en yeniden eskiye sıralı.</summary>
    public static IReadOnlyList<YedekDosyasi> MevcutYedekler()
    {
        string klasor = Klasor;

        if (!Directory.Exists(klasor))
        {
            return Array.Empty<YedekDosyasi>();
        }

        try
        {
            return new DirectoryInfo(klasor)
                .GetFiles(DosyaOnEki + "*")
                .Where(d => string.Equals(d.Extension, ".bak", StringComparison.OrdinalIgnoreCase)
                         || string.Equals(d.Extension, ".db", StringComparison.OrdinalIgnoreCase))
                .Select(d => new YedekDosyasi(d.FullName, d.Length, ZamanCoz(d)))
                .OrderByDescending(y => y.Zaman)
                .ToList();
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Yedek klasörü okunamadı: {Klasor}", klasor);
            return Array.Empty<YedekDosyasi>();
        }
    }

    /// <summary>En son yedeğin zamanı; hiç yedek yoksa null.</summary>
    public static DateTime? SonYedekZamani()
    {
        IReadOnlyList<YedekDosyasi> yedekler = MevcutYedekler();
        return yedekler.Count == 0 ? null : yedekler[0].Zaman;
    }

    /// <summary>Bu açılışta yedek alınması gerekiyor mu?</summary>
    public static bool GerekliMi()
    {
        if (!Etkin)
        {
            return false;
        }

        DateTime? son = SonYedekZamani();
        return son is null || DateTime.Now - son.Value >= Aralik;
    }

    /// <summary>Bir sonraki otomatik yedek için önerilen zaman.</summary>
    public static DateTime? SonrakiYedekZamani()
    {
        DateTime? son = SonYedekZamani();
        return son?.Add(Aralik);
    }

    /// <summary>
    /// Uygulama açılışında çağrılır. Yedek gerekiyorsa alır; hiçbir durumda
    /// istisna dışarı sızdırmaz (açılışı durdurmamalı).
    /// </summary>
    public static async Task HaftalikCalistirAsync()
    {
        try
        {
            if (!Etkin)
            {
                return;
            }

            if (!GerekliMi())
            {
                Log.Information("Haftalık yedek gerekmiyor. Son yedek: {Zaman}",
                    SonYedekZamani()?.ToString("dd.MM.yyyy HH:mm") ?? "yok");
                return;
            }

            Log.Information("Haftalık yedek başlatılıyor. Sağlayıcı: {Saglayici}",
                VeritabaniAyarlari.Saglayici);

            // YedekAlAsync sonucu kendisi loglar; burada yalnızca hatayı yutmayız.
            await YedekAlAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Haftalık yedek kontrolü başarısız oldu.");
        }
    }

    /// <summary>
    /// Yedeği hemen alır. Aynı anda ikinci bir çağrı gelirse beklemeden atlanır.
    /// </summary>
    public static async Task<YedekSonucu> YedekAlAsync()
    {
        if (!await Kilit.WaitAsync(0).ConfigureAwait(false))
        {
            return YedekSonucu.Atlandi("Başka bir yedekleme zaten sürüyor.");
        }

        try
        {
            string klasor = Klasor;
            Directory.CreateDirectory(klasor);

            string dosyaYolu = BenzersizDosyaYolu(klasor);

            var kronometre = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                if (VeritabaniAyarlari.SqliteMi)
                {
                    SqliteYedekle(dosyaYolu);
                }
                else
                {
                    await SqlServerYedekleAsync(dosyaYolu);
                }
            }
            catch (Exception ex)
            {
                // Başarısız deneme yarım dosya bırakmış olabilir.
                YarimDosyayiSil(dosyaYolu);

                (string surum, string hesap) = VeritabaniAyarlari.SqliteMi
                    ? (string.Empty, string.Empty)
                    : await SunucuBilgisiAsync().ConfigureAwait(false);

                Log.Error(ex,
                    "Yedek alınamadı. Hedef: {Dosya} | Sürüm: {Surum} | Servis hesabı: {Hesap}",
                    dosyaYolu,
                    string.IsNullOrWhiteSpace(surum) ? "-" : surum,
                    string.IsNullOrWhiteSpace(hesap) ? "-" : hesap);

                // Yalnızca gerçek yetki hatasında yetki önerisi gösterilir;
                // aksi hâlde kullanıcı yanlış yöne yönlendirilir.
                string ek = string.Empty;

                if (ex is SqlException sqlHata && YetkiHatasiMi(sqlHata))
                {
                    ek = Environment.NewLine + Environment.NewLine +
                         "SQL Server yedeği sunucu tarafında yazılır. " +
                         (string.IsNullOrWhiteSpace(hesap)
                             ? "Sunucu servis hesabının"
                             : $"'{hesap}' hesabının") +
                         " bu klasöre yazma yetkisi olmalı." +
                         Environment.NewLine +
                         "Yetki verilemiyorsa .env dosyasında " +
                         "ISTAKIP_BACKUP_FOLDER ile ortak bir klasör tanımla (örn. C:\\IsTakipYedek).";
                }

                return YedekSonucu.Hata(
                    $"Yedek alınamadı: {ex.Message}" +
                    Environment.NewLine + $"Hedef klasör: {klasor}" +
                    (string.IsNullOrWhiteSpace(surum) ? string.Empty : Environment.NewLine + $"Sunucu sürümü: {surum}") +
                    ek);
            }

            kronometre.Stop();

            long boyut = DosyaBoyutu(dosyaYolu);
            int silinen = EskileriTemizle();

            Log.Information("Yedek alındı: {Dosya} | Boyut: {Boyut} KB | Süre: {Sure} ms | Silinen eski yedek: {Silinen}",
                Path.GetFileName(dosyaYolu),
                (boyut / 1024.0).ToString("0.0"),
                kronometre.ElapsedMilliseconds,
                silinen);

            return YedekSonucu.Tamam(
                $"Yedek alındı: {Path.GetFileName(dosyaYolu)}",
                dosyaYolu);
        }
        finally
        {
            Kilit.Release();
        }
    }

    // =========================================================
    // SAĞLAYICIYA GÖRE YEDEK
    // =========================================================

    /// <summary>
    /// SQL Server: sunucu tarafında <c>BACKUP DATABASE</c> çalıştırır.
    /// Dosyayı sunucu yazar, bu yüzden SQL Server servis hesabının hedef klasöre
    /// yazma yetkisi olmalıdır (varsayılan olarak kullanıcı profilindeki
    /// klasörlere genellikle yoktur).
    ///
    /// <b>Sıkıştırma:</b> SQL Server Express sürümü <c>WITH COMPRESSION</c>
    /// seçeneğini desteklemez ("not supported on Express Edition"). Bu yüzden
    /// önce sıkıştırmalı denenir, Express hatası alınırsa sıkıştırmasız tekrar
    /// denenir. Böylece Express kurulumlarında ek ayar gerekmez.
    /// </summary>
    private static async Task SqlServerYedekleAsync(string dosyaYolu)
    {
        string baglantiDizesi = DbConfiguration.GetConnectionString();
        var builder = new SqlConnectionStringBuilder(baglantiDizesi);

        if (string.IsNullOrWhiteSpace(builder.InitialCatalog))
        {
            throw new InvalidOperationException(
                "Bağlantı dizesinde veritabanı adı (Initial Catalog) tanımlı değil.");
        }

        await using var baglanti = new SqlConnection(baglantiDizesi);
        await baglanti.OpenAsync().ConfigureAwait(false);

        // Express (EngineEdition 4) sıkıştırmayı desteklemez. Hata mesajını
        // ayrıştırmak yerine sürümü önceden sorarız; böylece başarısız bir
        // yedek denemesi log'a hata yazmaz.
        int? surum = await EngineEditionAsync(baglanti).ConfigureAwait(false);
        bool SIKISTIR = surum != 4;

        if (!SIKISTIR)
        {
            Log.Information("SQL Server Express tespit edildi; yedek sıkıştırmasız alınacak.");
        }

        try
        {
            await YedekKomutuCalistirAsync(baglanti, builder.InitialCatalog, dosyaYolu,
                SIKISTIR).ConfigureAwait(false);
        }
        catch (SqlException ex) when (SIKISTIR && SikistirmaDesteklenmiyor(ex))
        {
            // Sürüm bilgisi alınamamışsa (surum == null) buraya düşeriz.
            Log.Information(
                "Bu SQL Server sürümü yedek sıkıştırmayı desteklemiyor; " +
                "sıkıştırmasız yeniden deneniyor.");

            await YedekKomutuCalistirAsync(baglanti, builder.InitialCatalog, dosyaYolu,
                SIKISTIR: false).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// SQL Server EngineEdition: 2 = Standard, 3 = Enterprise, 4 = Express.
    /// Okunamazsa null döner ve çağıran güvenli varsayımla devam eder.
    /// </summary>
    private static async Task<int?> EngineEditionAsync(SqlConnection baglanti)
    {
        try
        {
            await using SqlCommand komut = baglanti.CreateCommand();
            komut.CommandTimeout = 10;
            komut.CommandText = "SELECT CONVERT(int, SERVERPROPERTY('EngineEdition'))";

            object? sonuc = await komut.ExecuteScalarAsync().ConfigureAwait(false);
            return sonuc is int deger ? deger : null;
        }
        catch
        {
            return null;
        }
    }

    private static async Task YedekKomutuCalistirAsync(
        SqlConnection baglanti, string veritabani, string dosyaYolu, bool SIKISTIR)
    {
        await using SqlCommand komut = baglanti.CreateCommand();
        komut.CommandTimeout = 300; // büyük veritabanlarında hazırlık uzun sürebilir

        komut.CommandText =
            "BACKUP DATABASE @veritabani TO DISK = @yol WITH INIT, " +
            (SIKISTIR ? "COMPRESSION, " : string.Empty) +
            "CHECKSUM, NAME = @ad";

        komut.Parameters.AddWithValue("@veritabani", veritabani);
        komut.Parameters.AddWithValue("@yol", dosyaYolu);
        komut.Parameters.AddWithValue("@ad",
            $"IsTakip yedek {DateTime.Now:yyyy-MM-dd HH:mm}");

        await komut.ExecuteNonQueryAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Hatanın nedeni "bu sürüm yedek sıkıştırmayı desteklemiyor" mu?
    /// SQL Server Express bu durumda 1844 dışında genel bir hata döndürür;
    /// mesaj metni tek güvenilir işarettir.
    /// </summary>
    private static bool SikistirmaDesteklenmiyor(SqlException ex)
    {
        // 1844: "BACKUP DATABASE WITH COMPRESSION is not supported on ..."
        if (ex.Number == 1844)
        {
            return true;
        }

        // Sunucu dili İngilizce değilse numara eşleşmez; metin yedek kontrol.
        return ex.Message.Contains("COMPRESSION", StringComparison.OrdinalIgnoreCase)
            && (ex.Message.Contains("not supported", StringComparison.OrdinalIgnoreCase)
                || ex.Message.Contains("desteklenmiyor", StringComparison.OrdinalIgnoreCase)
                || ex.Message.Contains("nicht unterstützt", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Sunucunun sürümü (Edition) ve servis hesabını döndürür. Yedek yazılamadığında
    /// hatanın kaynağını göstermek için kullanılır. Sorgu başarısız olursa boş
    /// değerler döner; yedek hatasını maskelemez.
    /// </summary>
    private static async Task<(string Surum, string Hesap)> SunucuBilgisiAsync()
    {
        try
        {
            await using var baglanti = new SqlConnection(DbConfiguration.GetConnectionString());
            await baglanti.OpenAsync().ConfigureAwait(false);

            await using SqlCommand komut = baglanti.CreateCommand();
            komut.CommandTimeout = 10;
            komut.CommandText =
                "SELECT CONVERT(nvarchar(128), SERVERPROPERTY('Edition')) + " +
                "'|' + ISNULL((SELECT TOP 1 service_account FROM sys.dm_server_services " +
                "WHERE servicename LIKE 'SQL Server (%'), '')";

            object? sonuc = await komut.ExecuteScalarAsync().ConfigureAwait(false);
            string metin = sonuc as string ?? string.Empty;
            string[] parcalar = metin.Split('|', 2);

            return (parcalar[0].Trim(),
                    parcalar.Length > 1 ? parcalar[1].Trim() : string.Empty);
        }
        catch
        {
            return (string.Empty, string.Empty);
        }
    }

    /// <summary>
    /// SQL Server hatası "hedefe yazamıyorum" türünde mi?
    /// 3201: yedek aygıtı açılamadı · 5120: dosya açılamadı (işletim sistemi hatası).
    /// </summary>
    private static bool YetkiHatasiMi(SqlException ex)
    {
        if (ex.Number is 3201 or 5120)
        {
            return true;
        }

        return ex.Message.Contains("Access is denied", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("Erişim engellendi", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("operating system error 5", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// SQLite: WAL dosyasındaki değişiklikleri ana dosyaya işleyip dosyayı kopyalar.
    /// Checkpoint yapılmazsa son işlemler yedeğe yansımayabilir.
    /// </summary>
    private static void SqliteYedekle(string dosyaYolu)
    {
        string kaynak = VeritabaniAyarlari.DosyaYolu;

        if (!File.Exists(kaynak))
        {
            throw new FileNotFoundException(
                $"SQLite veritabanı dosyası bulunamadı: {kaynak}", kaynak);
        }

        using (var baglanti = new SqliteConnection(DbConfiguration.GetSqliteConnectionString()))
        {
            baglanti.Open();

            using SqliteCommand komut = baglanti.CreateCommand();
            komut.CommandText = "PRAGMA wal_checkpoint(TRUNCATE);";
            komut.ExecuteNonQuery();
        }

        File.Copy(kaynak, dosyaYolu, overwrite: false);
    }

    // =========================================================
    // DOSYA İŞLEMLERİ
    // =========================================================

    /// <summary>
    /// <c>auto-backup-20261204-143012.bak</c> biçiminde, aynı saniyede ikinci
    /// yedek istenirse sonuna sayaç ekleyen benzersiz yol üretir.
    /// </summary>
    private static string BenzersizDosyaYolu(string klasor)
    {
        string kok = Path.Combine(klasor,
            DosyaOnEki + DateTime.Now.ToString(ZamanBicimi, CultureInfo.InvariantCulture));

        string aday = kok + Uzanti;

        for (int i = 2; File.Exists(aday); i++)
        {
            aday = $"{kok}-{i}{Uzanti}";
        }

        return aday;
    }

    /// <summary>En yeni <see cref="SaklananYedekSayisi"/> yedeği tutar, gerisini siler.</summary>
    private static int EskileriTemizle()
    {
        IReadOnlyList<YedekDosyasi> yedekler = MevcutYedekler();
        int silinen = 0;

        foreach (YedekDosyasi eski in yedekler.Skip(SaklananYedekSayisi))
        {
            try
            {
                File.Delete(eski.DosyaYolu);
                silinen++;
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Eski yedek silinemedi: {Dosya}", eski.Ad);
            }
        }

        return silinen;
    }

    private static void YarimDosyayiSil(string dosyaYolu)
    {
        try
        {
            if (File.Exists(dosyaYolu))
            {
                File.Delete(dosyaYolu);
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Yarım kalan yedek dosyası silinemedi: {Dosya}", dosyaYolu);
        }
    }

    /// <summary>
    /// SQL Server uzak bir makinede ise dosya istemciden görünmez; bu durumda
    /// 0 döner ve bu bir hata sayılmaz.
    /// </summary>
    private static long DosyaBoyutu(string dosyaYolu)
    {
        try
        {
            return File.Exists(dosyaYolu) ? new FileInfo(dosyaYolu).Length : 0;
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// Zamanı dosya adından okur; ad beklenen biçimde değilse son yazma zamanına düşer.
    /// </summary>
    private static DateTime ZamanCoz(FileInfo dosya)
    {
        string ad = Path.GetFileNameWithoutExtension(dosya.Name);

        if (ad.StartsWith(DosyaOnEki, StringComparison.OrdinalIgnoreCase))
        {
            string govde = ad[DosyaOnEki.Length..];

            // Beklenen uzunluk: "20261204-143012" (15 karakter).
            // Olası "-2", "-3" çakışma ekleri ilk 15 karakterden sonra kalır.
            if (govde.Length >= ZamanBicimi.Length)
            {
                string aday = govde[..ZamanBicimi.Length];

                if (DateTime.TryParseExact(aday, ZamanBicimi,
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime zaman))
                {
                    return zaman;
                }
            }
        }

        return dosya.LastWriteTime;
    }
}
