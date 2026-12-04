using System.Reflection;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace IsTakip.Context;

internal static class DbConfiguration
{
    public const string ConnectionStringName = "IsTakipDb";

    // .env / ortam değişkeni anahtarları. Tüm yapılandırma buradan okunur.
    private const string EnvSunucu = "ISTAKIP_DB_SERVER";
    private const string EnvVeritabani = "ISTAKIP_DB_NAME";
    private const string EnvKullanici = "ISTAKIP_DB_USER";
    private const string EnvSifre = "ISTAKIP_DB_PASSWORD";
    private const string EnvSifreleme = "ISTAKIP_DB_ENCRYPT";
    private const string EnvSertifika = "ISTAKIP_DB_TRUST_CERT";
    private const string EnvSaglayici = "ISTAKIP_DB_PROVIDER";

    /// <summary>Yedek klasörünü ezmek için .env anahtarı.</summary>
    public const string EnvYedekKlasoru = "ISTAKIP_BACKUP_FOLDER";

    /// <summary>Otomatik yedeği kapatmak için .env anahtarı.</summary>
    public const string EnvYedekEtkin = "ISTAKIP_BACKUP_ENABLED";

    // Geriye dönük: eski istemlerde bu ad kullanılıyordu.
    private const string PasswordEnvironmentVariable = EnvSifre;

    private const string UserSecretsIdKey = "UserSecretsId";

    private static bool _baslatildi;

    /// <summary>
    /// Aktif sağlayıcıyı .env dosyasından bir kez okur ve uygulama geneline yayar.
    /// Birden fazla çağrı güvenlidir.
    /// </summary>
    public static void Baslat()
    {
        if (_baslatildi)
        {
            return;
        }

        VeritabaniAyarlari.Ayarla(GetSaglayici());
        _baslatildi = true;
    }

    /// <summary>
    /// Aktif sağlayıcıyı <c>.env</c> içindeki <c>ISTAKIP_DB_PROVIDER</c> değerinden
    /// okur. Tanımsızsa SQL Server kabul edilir.
    /// </summary>
    public static VeritabaniSaglayici GetSaglayici()
    {
        string? deger = GetDeger(EnvSaglayici);

        if (string.IsNullOrWhiteSpace(deger))
        {
            return VeritabaniSaglayici.SqlServer;
        }

        if (System.Enum.TryParse(deger.Trim(), ignoreCase: true, out VeritabaniSaglayici saglayici))
        {
            return saglayici;
        }

        throw new InvalidOperationException(
            $"'{EnvSaglayici}' değeri tanınmadı: '{deger}'. " +
            $"Desteklenen değerler: {nameof(VeritabaniSaglayici.SqlServer)}, {nameof(VeritabaniSaglayici.Sqlite)}.");
    }

    /// <summary>
    /// Yapılandırmadan tek bir değer okur. Kaynak sırası: .env, user-secrets,
    /// ortam değişkenleri. Değer boşsa null döner.
    /// </summary>
    public static string? GetDeger(string anahtar)
    {
        string? deger = BuildConfiguration()[anahtar];
        return string.IsNullOrWhiteSpace(deger) ? null : deger;
    }

    /// <summary>
    /// SQLite bağlantı dizesi. Dosya yoksa ilk bağlantıda oluşturulur.
    /// </summary>
    public static string GetSqliteConnectionString()
    {
        Directory.CreateDirectory(VeritabaniAyarlari.Klasor);

        return new SqliteConnectionStringBuilder
        {
            DataSource = VeritabaniAyarlari.DosyaYolu,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared
        }.ToString();
    }

    public static string GetConnectionString()
    {
        // 1) Parçalı tanım (.env / ortam değişkeni): sunucu verilmişse
        //    bağlantı dizesi buradan kurulur.
        string? sunucu = GetDeger(EnvSunucu);

        if (!string.IsNullOrWhiteSpace(sunucu))
        {
            return ParcalardanOlustur(sunucu);
        }

        // 2) Tam bağlantı dizesi: yalnızca ConnectionStrings__IsTakipDb ortam değişkeni.
        IConfiguration configuration = BuildConfiguration();

        string? connectionString = configuration.GetConnectionString(ConnectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Bağlantı dizesi bulunamadı. .env dosyasına şu anahtarları ekleyin:\n" +
                $"  {EnvSunucu}, {EnvVeritabani}, {EnvKullanici}, {EnvSifre}\n" +
                $"Alternatif: 'ConnectionStrings__{ConnectionStringName}' ortam değişkeni.");
        }

        SqlConnectionStringBuilder sqlBuilder = new(connectionString);

        // Windows kimlik doğrulaması kullanılıyorsa parola gerekmez.
        if (UsesIntegratedSecurity(sqlBuilder))
        {
            return sqlBuilder.ConnectionString;
        }

        string? password = GetDeger(PasswordEnvironmentVariable);

        if (!string.IsNullOrWhiteSpace(password))
        {
            sqlBuilder.Password = password;
        }

        if (string.IsNullOrWhiteSpace(sqlBuilder.Password))
        {
            throw new InvalidOperationException(
                $"'{sqlBuilder.DataSource}' sunucusundaki '{sqlBuilder.InitialCatalog}' veritabanı için " +
                $"parola tanımlı değil. Aşağıdakilerden birini yapın:\n" +
                $"  • .env dosyasına '{EnvSifre}=<parola>' ekleyin\n" +
                $"  • '{EnvSunucu}', '{EnvVeritabani}', '{EnvKullanici}' ile parçalı tanım verin\n" +
                $"  • 'ConnectionStrings__{ConnectionStringName}' ile tam bağlantı dizesi verin\n" +
                $"Windows kimlik doğrulaması için bağlantı dizesine 'Integrated Security=True' ekleyin.");
        }

        return sqlBuilder.ConnectionString;
    }

    /// <summary>
    /// .env / ortam değişkenindeki parçalardan SQL Server bağlantı dizesi kurar.
    /// Zorunlu: sunucu, veritabanı, kullanıcı, parola.
    /// İsteğe bağlı: Encrypt (varsayılan true), TrustServerCertificate (varsayılan true).
    /// </summary>
    private static string ParcalardanOlustur(string sunucu)
    {
        string? veritabani = GetDeger(EnvVeritabani);
        string? kullanici = GetDeger(EnvKullanici);
        string? sifre = GetDeger(EnvSifre);

        var eksik = new List<string>();

        if (string.IsNullOrWhiteSpace(veritabani)) eksik.Add($"{EnvVeritabani} (Database)");
        if (string.IsNullOrWhiteSpace(kullanici)) eksik.Add($"{EnvKullanici} (User Id)");
        if (string.IsNullOrWhiteSpace(sifre)) eksik.Add($"{EnvSifre} (Password)");

        if (eksik.Count > 0)
        {
            throw new InvalidOperationException(
                $"'{EnvSunucu}' tanımlı ancak şu anahtarlar eksik: {string.Join(", ", eksik)}." +
                Environment.NewLine + "Proje kökündeki .env dosyasını tamamlayın.");
        }

        var builder = new SqlConnectionStringBuilder
        {
            DataSource = sunucu!.Trim(),
            InitialCatalog = veritabani!.Trim(),
            UserID = kullanici!.Trim(),
            Password = sifre!.Trim(),
            // Kullanıcı açıkça false demediyse güvenli varsayılan (şifrelenmiş bağlantı).
            Encrypt = BayrakOku(EnvSifreleme, varsayilan: true),
            TrustServerCertificate = BayrakOku(EnvSertifika, varsayilan: true)
        };

        return builder.ConnectionString;
    }

    /// <summary>
    /// true/1/yes → true, false/0/no → false, tanımsız veya anlaşılmaz → varsayılan.
    /// </summary>
    private static bool BayrakOku(string anahtar, bool varsayilan)
    {
        string? deger = GetDeger(anahtar);

        if (string.IsNullOrWhiteSpace(deger))
        {
            return varsayilan;
        }

        deger = deger.Trim();

        if (bool.TryParse(deger, out bool sonuc))
        {
            return sonuc;
        }

        return deger switch
        {
            "1" or "yes" or "evet" => true,
            "0" or "no" or "hayir" or "hayır" => false,
            _ => varsayilan
        };
    }

    private static IConfiguration BuildConfiguration()
    {
        // Tek kaynak: .env. appsettings dosyaları artık okunmuyor.
        IConfigurationBuilder builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddInMemoryCollection(EnvDosyasiniOku());

        // User Secrets yalnızca geliştirme ortamında kullanılır.
        // UserSecretsId tanımlı değilse bu adım sessizce atlanır.
        string? userSecretsId = typeof(DbConfiguration).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == UserSecretsIdKey)?.Value;

        if (!string.IsNullOrWhiteSpace(userSecretsId))
        {
            builder.AddUserSecrets(typeof(DbConfiguration).Assembly, optional: true);
        }

        return builder.AddEnvironmentVariables().Build();
    }

    /// <summary>
    /// Çalışma klasöründeki <c>.env</c> dosyasını okur ve yapılandırma
    /// anahtarlarına dönüştürür.
    ///
    /// Kabul edilen biçim:
    /// <code>
    /// # yorum satırı
    /// ISTAKIP_ADMIN_PASSWORD=BenimSifrem1
    /// ISTAKIP_ADMINISTRATOR_PASSWORD="tırnaklı değer"
    /// export ISTAKIP_ADMIN_PASSWORD=...   # baştaki "export" yok sayılır
    /// </code>
    ///
    /// Dosya yoksa boş sözlük döner; uygulama durmaz.
    /// </summary>
    private static Dictionary<string, string?> EnvDosyasiniOku()
    {
        var sonuc = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        string[] adaylar =
        {
            Path.Combine(AppContext.BaseDirectory, ".env"),
            Path.Combine(Directory.GetCurrentDirectory(), ".env")
        };

        string? yol = adaylar.FirstOrDefault(File.Exists);

        if (yol is null)
        {
            return sonuc;
        }

        try
        {
            foreach (string hamSatir in File.ReadAllLines(yol))
            {
                string satir = hamSatir.Trim();

                if (satir.Length == 0 || satir.StartsWith('#'))
                {
                    continue;
                }

                if (satir.StartsWith("export ", StringComparison.OrdinalIgnoreCase))
                {
                    satir = satir["export ".Length..].TrimStart();
                }

                int ayrac = satir.IndexOf('=');

                if (ayrac <= 0)
                {
                    continue;
                }

                string anahtar = satir[..ayrac].Trim();
                string deger = satir[(ayrac + 1)..].Trim();

                // Değer tırnak içindeyse tırnakları at.
                if (deger.Length >= 2 &&
                    ((deger[0] == '"' && deger[^1] == '"') ||
                     (deger[0] == '\'' && deger[^1] == '\'')))
                {
                    deger = deger[1..^1];
                }

                sonuc[anahtar] = deger;
            }
        }
        catch (Exception ex)
        {
            // .env okunamazsa uygulamayı düşürmeyiz; şifre eksikse
            // DatabaseBaslatici anlaşılır bir hata verir.
            Log.Warning(ex, ".env dosyası okunamadı: {Yol}", yol);
        }

        return sonuc;
    }

    private static bool UsesIntegratedSecurity(SqlConnectionStringBuilder sqlBuilder)
    {
        return sqlBuilder.IntegratedSecurity ||
               string.Equals(sqlBuilder.Authentication.ToString(), "ActiveDirectoryIntegrated", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(sqlBuilder.Authentication.ToString(), "ActiveDirectoryDefault", StringComparison.OrdinalIgnoreCase);
    }
}
