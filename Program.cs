using IsTakip.Context;
using IsTakip.Forms;
using IsTakip.Services;
using Serilog;

namespace IsTakip
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Loglama.Baslat();

            // Yakalanmamış hatalar günlüğe yazılsın.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.ThreadException += (_, e) =>
                Log.Error(e.Exception, "Yakalanmamış arayüz hatası");

            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
                Log.Fatal(e.ExceptionObject as Exception, "Yakalanmamış uygulama hatası");

            TaskScheduler.UnobservedTaskException += (_, e) =>
            {
                Log.Error(e.Exception, "Gözlemlenmemiş asenkron görev hatası");
                e.SetObserved();
            };

            try
            {
                DbConfiguration.Baslat();

                Log.Information("Uygulama başlatılıyor. Sürüm: {Surum} | Sağlayıcı: {Saglayici} | Günlük klasörü: {LogKlasoru}",
                    typeof(Program).Assembly.GetName().Version,
                    VeritabaniAyarlari.Saglayici.ToString(),
                    Loglama.LogKlasoru);

                ApplicationConfiguration.Initialize();

                // Dil motoru erken yüklenir; böylece açılış hataları da çevrilebilir.
                // Veritabanı henüz yoksa sessizce Türkçe ile devam eder.
                DilService.Baslat();

                if (!VeritabaniHazirla())
                {
                    return;
                }

                // İlk kurulumda tablolar yeni oluştuysa dili yeniden yükle.
                DilService.Baslat();

                // Haftalık otomatik yedek: son yedek 7 günden eskiyse (veya hiç yoksa)
                // alınır. Arayüzü bloklamaması için arka planda çalışır.
                _ = Task.Run(Yedekleme.HaftalikCalistirAsync);

                Application.Run(new Form1());

                Log.Information("Uygulama normal şekilde kapatıldı.");
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Uygulama beklenmeyen bir hatayla sonlandı.");

                SupportService.HataGoster("Uygulama beklenmeyen bir hatayla sonlandı.");
            }
            finally
            {
                Loglama.Kapat();
            }
        }

        /// <summary>
        /// Veritabanını hazırlar; başarısız olursa hatayı günlüğe yazıp kullanıcıya gösterir.
        /// </summary>
        private static bool VeritabaniHazirla()
        {
            try
            {
                DatabaseBaslatici.Hazirla();
                Log.Information("Veritabanı hazır.");
                return true;
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Veritabanı hazırlanamadı. Uygulama başlatılamıyor.");

                SupportService.HataGoster("Veritabanı hazırlanamadı. Uygulama başlatılamıyor.");

                return false;
            }
        }
    }
}
