using System.Reflection;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace IsTakip.Context;

/// <summary>
/// Veritabanı bağlantı dizesini yapılandırmadan okur.
/// Parola kaynak kodda veya depodaki appsettings.json içinde tutulmaz.
///
/// Okuma sırası (sonraki öncekini ezer):
///   1) appsettings.json -> ConnectionStrings:IsTakipDb (parolasız)
///   2) User Secrets (dotnet user-secrets set ...)
///   3) Ortam değişkenleri (ConnectionStrings__IsTakipDb / ISTAKIP_DB_PASSWORD)
/// </summary>
internal static class DbConfiguration
{
    public const string ConnectionStringName = "IsTakipDb";
    private const string PasswordEnvironmentVariable = "ISTAKIP_DB_PASSWORD";
    private const string UserSecretsIdKey = "UserSecretsId";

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
