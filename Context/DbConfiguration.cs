using System.Reflection;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace IsTakip.Context;

internal static class DbConfiguration
{
    public const string ConnectionStringName = "IsTakipDb";
    private const string PasswordEnvironmentVariable = "ISTAKIP_DB_PASSWORD";
    private const string UserSecretsIdKey = "UserSecretsId";

    private static bool _baslatildi;

    /// <summary>
    /// Aktif sağlayıcıyı appsettings.json'dan bir kez okur ve uygulama geneline yayar.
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
    /// "Database:Provider" anahtarını okur. Anahtar yoksa SQL Server kabul edilir,
    /// böylece mevcut kurulumlar etkilenmez.
    /// </summary>
    public static VeritabaniSaglayici GetSaglayici()
    {
        string? deger = BuildConfiguration()[VeritabaniAyarlari.SaglayiciAnahtari];

        if (string.IsNullOrWhiteSpace(deger))
        {
            return VeritabaniSaglayici.SqlServer;
        }

        if (System.Enum.TryParse(deger.Trim(), ignoreCase: true, out VeritabaniSaglayici saglayici))
        {
            return saglayici;
        }

        throw new InvalidOperationException(
            $"'{VeritabaniAyarlari.SaglayiciAnahtari}' değeri tanınmadı: '{deger}'. " +
            $"Desteklenen değerler: {nameof(VeritabaniSaglayici.SqlServer)}, {nameof(VeritabaniSaglayici.Sqlite)}.");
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
        IConfiguration configuration = BuildConfiguration();

        string? connectionString = configuration.GetConnectionString(ConnectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Bağlantı dizesi bulunamadı. appsettings.json içinde " +
                $"'ConnectionStrings:{ConnectionStringName}' tanımlayın veya " +
                $"'ConnectionStrings__{ConnectionStringName}' ortam değişkenini ayarlayın.");
        }

        SqlConnectionStringBuilder sqlBuilder = new(connectionString);

        // Windows kimlik doğrulaması kullanılıyorsa parola gerekmez.
        if (UsesIntegratedSecurity(sqlBuilder))
        {
            return sqlBuilder.ConnectionString;
        }

        string? password = Environment.GetEnvironmentVariable(PasswordEnvironmentVariable);

        if (!string.IsNullOrWhiteSpace(password))
        {
            sqlBuilder.Password = password;
        }

        if (string.IsNullOrWhiteSpace(sqlBuilder.Password))
        {
            throw new InvalidOperationException(
                $"'{sqlBuilder.DataSource}' sunucusundaki '{sqlBuilder.InitialCatalog}' veritabanı için " +
                $"parola tanımlı değil. Aşağıdakilerden birini yapın:\n" +
                $"  • dotnet user-secrets set \"ConnectionStrings:{ConnectionStringName}\" \"...\"\n" +
                $"  • '{PasswordEnvironmentVariable}' ortam değişkenini ayarlayın\n" +
                $"  • 'ConnectionStrings__{ConnectionStringName}' ile tam bağlantı dizesi verin\n" +
                $"Windows kimlik doğrulaması için bağlantı dizesine 'Integrated Security=True' ekleyin.");
        }

        return sqlBuilder.ConnectionString;
    }

    private static IConfiguration BuildConfiguration()
    {
        IConfigurationBuilder builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);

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

    private static bool UsesIntegratedSecurity(SqlConnectionStringBuilder sqlBuilder)
    {
        return sqlBuilder.IntegratedSecurity ||
               string.Equals(sqlBuilder.Authentication.ToString(), "ActiveDirectoryIntegrated", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(sqlBuilder.Authentication.ToString(), "ActiveDirectoryDefault", StringComparison.OrdinalIgnoreCase);
    }
}
