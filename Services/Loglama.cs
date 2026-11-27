using IsTakip.Context;
using Serilog;
using Serilog.Events;

namespace IsTakip.Services;

/// <summary>
/// Uygulama genelindeki Serilog yapılandırması.
/// Günlükler %LOCALAPPDATA%\IsTakip\Logs\istakip-YYYYMMDD.log dosyasına yazılır.
/// </summary>
public static class Loglama
{
    private static bool _baslatildi;

    public static string LogKlasoru { get; } = Path.Combine(VeritabaniAyarlari.Klasor, "Logs");

    /// <summary>
    /// Serilog'u bir kez yapılandırır. Birden fazla çağrı güvenlidir.
    /// Günlük dosyası açılamazsa uygulama sessiz günlükleyici ile çalışmaya devam eder.
    /// </summary>
    public static void Baslat()
    {
        if (_baslatildi)
        {
            return;
        }

        _baslatildi = true;

        try
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Is(SeviyeOku())
                // EF Core'un Information seviyesindeki SQL gürültüsünü kıs.
                .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
                .Enrich.WithProperty("Uygulama", "IsTakip")
                .WriteTo.File(
                    path: Path.Combine(LogKlasoru, "istakip-.log"),
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    fileSizeLimitBytes: 10 * 1024 * 1024,
                    rollOnFileSizeLimit: true,
                    shared: true,
                    outputTemplate:
                        "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}" +
                        "{NewLine}{Exception}")
                .CreateLogger();
        }
        catch
        {
            // Günlük altyapısı kurulamazsa uygulamayı durdurmayız; hiçbir yere yazmayan
            // bir günlükleyici ile devam ederiz.
            Log.Logger = new LoggerConfiguration().CreateLogger();
        }
    }

    /// <summary>Bekleyen günlük kayıtlarını diske yazar ve Serilog'u kapatır.</summary>
    public static void Kapat()
    {
        Log.CloseAndFlush();
    }

    /// <summary>
    /// ISTAKIP_LOG_SEVIYESI ortam değişkeni ile seviye değiştirilebilir
    /// (Verbose, Debug, Information, Warning, Error, Fatal). Varsayılan: Information.
    /// </summary>
    private static LogEventLevel SeviyeOku()
    {
        string? deger = Environment.GetEnvironmentVariable("ISTAKIP_LOG_SEVIYESI");

        return System.Enum.TryParse(deger, ignoreCase: true, out LogEventLevel seviye)
            ? seviye
            : LogEventLevel.Information;
    }
}
