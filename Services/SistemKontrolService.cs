using System.Data.Common;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using IsTakip.Context;
using IsTakip.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Services;

public enum KontrolDurumu
{
    Basarili,
    Uyari,
    Hata,
    Bilgi
}

public sealed class KontrolSonucu
{
    public required string Baslik { get; init; }
    public required string Kategori { get; init; }
    public KontrolDurumu Durum { get; init; }
    public required string Mesaj { get; init; }
    public string Detay { get; init; } = string.Empty;

    public static KontrolSonucu Basarili(string baslik, string kategori, string mesaj, string detay = "")
        => new() { Baslik = baslik, Kategori = kategori, Durum = KontrolDurumu.Basarili, Mesaj = mesaj, Detay = detay };

    public static KontrolSonucu Uyari(string baslik, string kategori, string mesaj, string detay = "")
        => new() { Baslik = baslik, Kategori = kategori, Durum = KontrolDurumu.Uyari, Mesaj = mesaj, Detay = detay };

    public static KontrolSonucu Hata(string baslik, string kategori, string mesaj, string detay = "")
        => new() { Baslik = baslik, Kategori = kategori, Durum = KontrolDurumu.Hata, Mesaj = mesaj, Detay = detay };

    public static KontrolSonucu Bilgi(string baslik, string kategori, string mesaj, string detay = "")
        => new() { Baslik = baslik, Kategori = kategori, Durum = KontrolDurumu.Bilgi, Mesaj = mesaj, Detay = detay };
}

public sealed class SistemKontrolRaporu
{
    public DateTime KontrolZamani { get; } = DateTime.Now;
    public List<KontrolSonucu> Sonuclar { get; } = new();

    public int BasariliSayisi => Sonuclar.Count(x => x.Durum == KontrolDurumu.Basarili);
    public int UyariSayisi => Sonuclar.Count(x => x.Durum == KontrolDurumu.Uyari);
    public int HataSayisi => Sonuclar.Count(x => x.Durum == KontrolDurumu.Hata);

    public KontrolDurumu GenelDurum =>
        HataSayisi > 0 ? KontrolDurumu.Hata :
        UyariSayisi > 0 ? KontrolDurumu.Uyari :
        KontrolDurumu.Basarili;
}

/// <summary>
/// Sistem Kontrol Merkezi'nin veri kaynağı.
/// Tüm kontroller gerçek veritabanı, dosya sistemi ve assembly bilgilerini okur;
/// hiçbir kayıt oluşturmaz, değiştirmez veya silmez.
/// </summary>
public class SistemKontrolService
{
    private static readonly string[] BeklenenRoller =
    {
        Enum.RoleEnum.Admin.ToString(),
        Enum.RoleEnum.Staff.ToString(),
        Enum.RoleEnum.Employe.ToString()
    };

    public async Task<SistemKontrolRaporu> KontrolleriCalistirAsync()
    {
        var rapor = new SistemKontrolRaporu();

        await Ekle(rapor, "Veritabanı", SaglayiciKontrolu, "Sağlayıcı Yapılandırması");
        await Ekle(rapor, "Veritabanı", BaglantiKontrolu, "Veritabanı Bağlantısı");
        await Ekle(rapor, "Veritabanı", SqliteDosyaKontrolu, "SQLite Dosyası");
        await Ekle(rapor, "Veritabanı", TabloKontrolu, "Tablolar");
        await Ekle(rapor, "Veritabanı", MigrationKontrolu, "Migration Durumu");
        await Ekle(rapor, "Veritabanı", VarsayilanKayitKontrolu, "Varsayılan Kayıtlar");
        await Ekle(rapor, "Servis", GelirServisiKontrolu, "Gelir Servisi");
        await Ekle(rapor, "Servis", GiderServisiKontrolu, "Gider Servisi");
        await Ekle(rapor, "Servis", KullaniciRolKontrolu, "Kullanıcı / Rol İlişkileri");
        await Ekle(rapor, "Servis", LisansKontrolu, "Lisans Durumu");
        Ekle(rapor, UygulamaKontrolu());
        Ekle(rapor, GunlukKontrolu());

        return rapor;
    }

    // =========================================================
    // YARDIMCILAR
    // =========================================================

    private static void Ekle(SistemKontrolRaporu rapor, KontrolSonucu sonuc)
    {
        rapor.Sonuclar.Add(sonuc);
    }

    private static async Task Ekle(
        SistemKontrolRaporu rapor,
        string kategori,
        Func<Task<KontrolSonucu>> kontrol,
        string baslik)
    {
        try
        {
            rapor.Sonuclar.Add(await kontrol());
        }
        catch (Exception ex)
        {
            rapor.Sonuclar.Add(KontrolSonucu.Hata(baslik, kategori,
                "Kontrol çalıştırılamadı: " + ex.Message, ex.ToString()));
        }
    }

    // =========================================================
    // VERİTABANI
    // =========================================================

    private static Task<KontrolSonucu> SaglayiciKontrolu()
    {
        DbConfiguration.Baslat();

        string ad = VeritabaniAyarlari.Saglayici.ToString();
        string hedef = VeritabaniAyarlari.SqliteMi
            ? VeritabaniAyarlari.DosyaYolu
            : "appsettings.json → ConnectionStrings:IsTakipDb";

        return Task.FromResult(KontrolSonucu.Bilgi(
            "Sağlayıcı Yapılandırması", "Veritabanı",
            $"Aktif sağlayıcı: {ad}",
            $"Sağlayıcı: {ad}\nHedef: {hedef}\nAyar anahtarı: {VeritabaniAyarlari.SaglayiciAnahtari}"));
    }

    private static async Task<KontrolSonucu> BaglantiKontrolu()
    {
        var sw = Stopwatch.StartNew();

        using var context = DbContextFactory.Olustur();
        bool baglandi = await context.Database.CanConnectAsync();

        sw.Stop();

        string hedef = VeritabaniAyarlari.SqliteMi
            ? VeritabaniAyarlari.DosyaYolu
            : context.Database.GetDbConnection().DataSource + " / " +
              context.Database.GetDbConnection().Database;

        return baglandi
            ? KontrolSonucu.Basarili("Veritabanı Bağlantısı", "Veritabanı",
                $"Bağlantı kuruldu ({sw.ElapsedMilliseconds} ms)",
                $"Hedef: {hedef}\nSağlayıcı: {VeritabaniAyarlari.Saglayici}\nSüre: {sw.ElapsedMilliseconds} ms")
            : KontrolSonucu.Hata("Veritabanı Bağlantısı", "Veritabanı",
                "Veritabanına bağlanılamadı.",
                $"Hedef: {hedef}\nSağlayıcı: {VeritabaniAyarlari.Saglayici}");
    }

    private static Task<KontrolSonucu> SqliteDosyaKontrolu()
    {
        if (!VeritabaniAyarlari.SqliteMi)
        {
            return Task.FromResult(KontrolSonucu.Bilgi(
                "SQLite Dosyası", "Veritabanı",
                "SQLite kullanılmıyor.",
                $"Aktif sağlayıcı: {VeritabaniAyarlari.Saglayici}"));
        }

        string yol = VeritabaniAyarlari.DosyaYolu;
        string wal = yol + "-wal";
        string shm = yol + "-shm";

        if (!File.Exists(yol))
        {
            return Task.FromResult(KontrolSonucu.Hata(
                "SQLite Dosyası", "Veritabanı",
                "Veritabanı dosyası bulunamadı.",
                $"Beklenen yol: {yol}"));
        }

        var bilgi = new FileInfo(yol);
        long walBoyut = File.Exists(wal) ? new FileInfo(wal).Length : 0;

        string erisim;
        KontrolDurumu durum;

        try
        {
            using var stream = new FileStream(yol, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
            erisim = "Dosya okuma/yazma erişimi doğrulandı.";
            durum = KontrolDurumu.Basarili;
        }
        catch (Exception ex)
        {
            erisim = "Dosya erişimi başarısız: " + ex.Message;
            durum = KontrolDurumu.Hata;
        }

        // WAL dosyası ana dosyadan büyükse veri henüz ana dosyaya işlenmemiş olabilir.
        if (durum == KontrolDurumu.Basarili && walBoyut > bilgi.Length)
        {
            durum = KontrolDurumu.Uyari;
            erisim += "\nWAL dosyası ana dosyadan büyük; yedek alırken .db-wal ve .db-shm dosyalarını da kopyalayın.";
        }

        string detay =
            $"Dosya: {yol}\n" +
            $"Boyut: {bilgi.Length / 1024.0:0.0} KB\n" +
            $"Son değişiklik: {bilgi.LastWriteTime:dd.MM.yyyy HH:mm:ss}\n" +
            $"WAL boyutu: {walBoyut / 1024.0:0.0} KB\n" +
            $"SHM: {(File.Exists(shm) ? "var" : "yok")}\n" +
            erisim;

        string mesaj = durum == KontrolDurumu.Basarili
            ? $"Dosya erişilebilir ({bilgi.Length / 1024.0:0.0} KB)"
            : "Dosya erişilebilir ancak dikkat edilmesi gereken durum var.";

        return Task.FromResult(new KontrolSonucu
        {
            Baslik = "SQLite Dosyası",
            Kategori = "Veritabanı",
            Durum = durum,
            Mesaj = mesaj,
            Detay = detay
        });
    }

    private static async Task<KontrolSonucu> TabloKontrolu()
    {
        using var context = DbContextFactory.Olustur();

        var beklenen = context.Model.GetEntityTypes()
            .Select(t => t.GetTableName())
            .Where(ad => !string.IsNullOrWhiteSpace(ad))
            .Select(ad => ad!)
            .Distinct()
            .OrderBy(ad => ad)
            .ToList();

        var mevcut = await MevcutTablolarAsync(context);

        var eksik = beklenen.Except(mevcut).ToList();
        var fazla = mevcut.Except(beklenen)
            .Where(ad => !ad.StartsWith("sqlite_", StringComparison.OrdinalIgnoreCase))
            .ToList();

        string detay =
            $"Beklenen tablo: {beklenen.Count}\n" +
            $"Mevcut tablo: {mevcut.Count}\n" +
            $"Eksik: {(eksik.Count == 0 ? "yok" : string.Join(", ", eksik))}\n" +
            $"Model dışı: {(fazla.Count == 0 ? "yok" : string.Join(", ", fazla))}";

        if (eksik.Count > 0)
            return KontrolSonucu.Hata("Tablolar", "Veritabanı",
                $"{eksik.Count} tablo eksik: {string.Join(", ", eksik)}", detay);

        if (fazla.Count > 0)
            return KontrolSonucu.Uyari("Tablolar", "Veritabanı",
                $"{fazla.Count} model dışı tablo var: {string.Join(", ", fazla)}", detay);

        return KontrolSonucu.Basarili("Tablolar", "Veritabanı",
            $"Tüm tablolar mevcut ({mevcut.Count})", detay);
    }

    private static async Task<List<string>> MevcutTablolarAsync(IsTakipDbContext context)
    {
        var baglanti = context.Database.GetDbConnection();

        if (baglanti.State != System.Data.ConnectionState.Open)
            await baglanti.OpenAsync();

        string sorgu = VeritabaniAyarlari.SqliteMi
            ? "SELECT name FROM sqlite_master WHERE type = 'table'"
            : "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'";

        await using DbCommand komut = baglanti.CreateCommand();
        komut.CommandText = sorgu;

        var tablolar = new List<string>();

        await using var okuyucu = await komut.ExecuteReaderAsync();
        while (await okuyucu.ReadAsync())
        {
            tablolar.Add(okuyucu.GetString(0));
        }

        return tablolar;
    }

    private static async Task<KontrolSonucu> MigrationKontrolu()
    {
        using var context = DbContextFactory.Olustur();

        var migrationlar = context.Database.GetMigrations().ToList();
        var bekleyen = context.Database.GetPendingMigrations().ToList();

        string detay =
            $"Uygulanmış migration tanımı: {migrationlar.Count}\n" +
            $"Bekleyen migration: {bekleyen.Count}" +
            (bekleyen.Count > 0 ? "\n" + string.Join("\n", bekleyen) : string.Empty);

        if (migrationlar.Count == 0)
        {
            return KontrolSonucu.Uyari("Migration Durumu", "Veritabanı",
                "Migration tanımı yok; şema EnsureCreated ile oluşturuluyor.", detay);
        }

        if (bekleyen.Count > 0)
        {
            return KontrolSonucu.Hata("Migration Durumu", "Veritabanı",
                $"{bekleyen.Count} migration uygulanmamış.", detay);
        }

        return KontrolSonucu.Basarili("Migration Durumu", "Veritabanı",
            "Tüm migration'lar uygulanmış.", detay);
    }

    private static async Task<KontrolSonucu> VarsayilanKayitKontrolu()
    {
        using var context = DbContextFactory.Olustur();

        var roller = await context.Roles.Select(r => r.RoleName).ToListAsync();
        int odemeTipi = await context.OdemeTipleri.CountAsync();
        int kullanici = await context.Users.CountAsync();
        int gelirTuru = await context.GelirTurleri.CountAsync();
        int giderKategori = await context.GiderKategorileri.CountAsync();

        var eksikRoller = BeklenenRoller.Except(roller).ToList();
        var uyarilar = new List<string>();

        if (eksikRoller.Count > 0) uyarilar.Add("Eksik rol: " + string.Join(", ", eksikRoller));
        if (odemeTipi == 0) uyarilar.Add("Ödeme tipi tanımlı değil.");
        if (kullanici == 0) uyarilar.Add("Kullanıcı yok.");
        if (gelirTuru == 0) uyarilar.Add("Gelir türü tanımlı değil.");
        if (giderKategori == 0) uyarilar.Add("Gider kategorisi tanımlı değil.");

        string detay =
            $"Roller: {string.Join(", ", roller)}\n" +
            $"Kullanıcı: {kullanici}\n" +
            $"Ödeme tipi: {odemeTipi}\n" +
            $"Gelir türü: {gelirTuru}\n" +
            $"Gider kategorisi: {giderKategori}";

        if (eksikRoller.Count > 0 || kullanici == 0)
            return KontrolSonucu.Hata("Varsayılan Kayıtlar", "Veritabanı",
                string.Join(" · ", uyarilar), detay);

        if (uyarilar.Count > 0)
            return KontrolSonucu.Uyari("Varsayılan Kayıtlar", "Veritabanı",
                string.Join(" · ", uyarilar), detay);

        return KontrolSonucu.Basarili("Varsayılan Kayıtlar", "Veritabanı",
            "Roller ve temel tanımlar tam.", detay);
    }

    // =========================================================
    // SERVİSLER
    // =========================================================

    private static async Task<KontrolSonucu> GelirServisiKontrolu()
    {
        using var context = DbContextFactory.Olustur();

        int adet = await context.Gelirler.CountAsync();
        decimal toplam = await new GelirService().TumGelir();

        return KontrolSonucu.Basarili("Gelir Servisi", "Servis",
            $"Çalışıyor · {adet} kayıt",
            $"Gelir kaydı: {adet}\nToplam tutar: {toplam:N2} ₺");
    }

    private static async Task<KontrolSonucu> GiderServisiKontrolu()
    {
        using var context = DbContextFactory.Olustur();

        int adet = await context.Giderler.CountAsync();
        decimal toplam = await new GiderService().GetTotalGider();

        return KontrolSonucu.Basarili("Gider Servisi", "Servis",
            $"Çalışıyor · {adet} kayıt",
            $"Gider kaydı: {adet}\nToplam tutar: {toplam:N2} ₺");
    }

    private static async Task<KontrolSonucu> KullaniciRolKontrolu()
    {
        using var context = DbContextFactory.Olustur();

        int kullanici = await context.Users.CountAsync();
        int aktif = await context.Users.CountAsync(u => u.IsActive);
        int rol = await context.Roles.CountAsync();
        int atama = await context.UserRoles.CountAsync();

        var rolsuz = await context.Users
            .Where(u => !u.UserRoles.Any())
            .Select(u => u.UserName)
            .ToListAsync();

        var kullanilmayan = await context.Roles
            .Where(r => !r.UserRoles.Any())
            .Select(r => r.RoleName)
            .ToListAsync();

        string detay =
            $"Kullanıcı: {kullanici} (aktif {aktif})\n" +
            $"Rol: {rol}\n" +
            $"Rol ataması: {atama}\n" +
            $"Rolsüz kullanıcı: {(rolsuz.Count == 0 ? "yok" : string.Join(", ", rolsuz))}\n" +
            $"Kullanılmayan rol: {(kullanilmayan.Count == 0 ? "yok" : string.Join(", ", kullanilmayan))}";

        if (rolsuz.Count > 0)
            return KontrolSonucu.Hata("Kullanıcı / Rol İlişkileri", "Servis",
                $"{rolsuz.Count} kullanıcının rolü yok.", detay);

        if (kullanilmayan.Count > 0)
            return KontrolSonucu.Uyari("Kullanıcı / Rol İlişkileri", "Servis",
                $"{kullanilmayan.Count} rol hiçbir kullanıcıya atanmamış.", detay);

        return KontrolSonucu.Basarili("Kullanıcı / Rol İlişkileri", "Servis",
            $"{kullanici} kullanıcı, {rol} rol tutarlı.", detay);
    }

    private static async Task<KontrolSonucu> LisansKontrolu()
    {
        using var context = DbContextFactory.Olustur();

        var lisans = await context.Lisanslar.FirstOrDefaultAsync();

        if (lisans == null)
            return KontrolSonucu.Hata("Lisans Durumu", "Servis",
                "Lisans kaydı bulunamadı.", "Lisanslar tablosu boş.");

        int kalanGun = (lisans.ExpirationDate.Date - DateTime.Today).Days;

        string detay =
            $"Lisans anahtarı: {lisans.LisansKey}\n" +
            $"Aktif: {(lisans.IsActive ? "evet" : "hayır")}\n" +
            $"Bitiş: {lisans.ExpirationDate:dd.MM.yyyy HH:mm}\n" +
            $"Kalan gün: {kalanGun}\n" +
            $"Oluşturma: {lisans.CreatedDate:dd.MM.yyyy HH:mm}";

        if (!lisans.IsActive)
            return KontrolSonucu.Hata("Lisans Durumu", "Servis", "Lisans pasif.", detay);

        if (kalanGun < 0)
            return KontrolSonucu.Hata("Lisans Durumu", "Servis", "Lisans süresi dolmuş.", detay);

        if (kalanGun <= 30)
            return KontrolSonucu.Uyari("Lisans Durumu", "Servis", $"Lisansın bitmesine {kalanGun} gün kaldı.", detay);

        return KontrolSonucu.Basarili("Lisans Durumu", "Servis", $"Lisans geçerli ({kalanGun} gün).", detay);
    }

    // =========================================================
    // UYGULAMA VE GÜNLÜKLER
    // =========================================================

    private static KontrolSonucu UygulamaKontrolu()
    {
#if DEBUG
        const string yapilandirma = "Debug";
#else
        const string yapilandirma = "Release";
#endif

        Assembly assembly = typeof(SistemKontrolService).Assembly;
        string? konum = assembly.Location;
        var dosya = string.IsNullOrEmpty(konum) ? null : new FileInfo(konum);

        var sorunlar = new List<string>();
        var uyarilar = new List<string>();

        if (dosya == null || !dosya.Exists)
            uyarilar.Add("Assembly dosyası diskte bulunamadı (tek dosya yayını olabilir).");

        bool appDataYazilabilir;
        try
        {
            Directory.CreateDirectory(VeritabaniAyarlari.Klasor);
            string deneme = Path.Combine(VeritabaniAyarlari.Klasor, ".yazma-testi");
            File.WriteAllText(deneme, "test");
            File.Delete(deneme);
            appDataYazilabilir = true;
        }
        catch (Exception ex)
        {
            appDataYazilabilir = false;
            sorunlar.Add("Veri klasörüne yazılamıyor: " + ex.Message);
        }

        string detay =
            $"Sürüm: {assembly.GetName().Version}\n" +
            $"Yapılandırma: {yapilandirma}\n" +
            $"Hedef çerçeve: {AppContext.TargetFrameworkName}\n" +
            $"Çalışma ortamı: {RuntimeInformation.FrameworkDescription}\n" +
            $"Mimari: {RuntimeInformation.ProcessArchitecture}\n" +
            $"Başlangıç klasörü: {AppContext.BaseDirectory}\n" +
            $"Executive: {Environment.ProcessPath}\n" +
            $"Veri klasörü: {VeritabaniAyarlari.Klasor} (yazılabilir: {(appDataYazilabilir ? "evet" : "hayır")})" +
            (dosya != null && dosya.Exists
                ? $"\nDerleme zamanı: {dosya.LastWriteTime:dd.MM.yyyy HH:mm}\nAssembly boyutu: {dosya.Length / 1024:N0} KB"
                : string.Empty);

        if (sorunlar.Count > 0)
            return KontrolSonucu.Hata("Uygulama / Derleme", "Uygulama", string.Join(" · ", sorunlar), detay);

        if (uyarilar.Count > 0)
            return KontrolSonucu.Uyari("Uygulama / Derleme", "Uygulama", string.Join(" · ", uyarilar), detay);

        return KontrolSonucu.Basarili("Uygulama / Derleme", "Uygulama",
            $"Sürüm {assembly.GetName().Version} · {yapilandirma}", detay);
    }

    private static KontrolSonucu GunlukKontrolu()
    {
        string klasor = Loglama.LogKlasoru;

        if (!Directory.Exists(klasor))
            return KontrolSonucu.Bilgi("Son Hata Kayıtları", "Günlükler",
                "Henüz günlük dosyası oluşmamış.", $"Klasör: {klasor}");

        var dosya = new DirectoryInfo(klasor)
            .GetFiles("istakip-*.log")
            .OrderByDescending(f => f.LastWriteTime)
            .FirstOrDefault();

        if (dosya == null)
            return KontrolSonucu.Bilgi("Son Hata Kayıtları", "Günlükler",
                "Henüz günlük dosyası oluşmamış.", $"Klasör: {klasor}");

        // Dosyanın son 200 satırını oku (dosya büyük olabilir).
        var satirlar = new Queue<string>();
        using (var reader = new StreamReader(new FileStream(
            dosya.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)))
        {
            while (reader.ReadLine() is { } satir)
            {
                satirlar.Enqueue(satir);
                if (satirlar.Count > 200) satirlar.Dequeue();
            }
        }

        var hatalar = satirlar
            .Where(s => s.Contains("[ERR]") || s.Contains("[FTL]"))
            .ToList();

        string detay =
            $"Dosya: {dosya.Name}\n" +
            $"Boyut: {dosya.Length / 1024.0:0.0} KB\n" +
            $"Son yazma: {dosya.LastWriteTime:dd.MM.yyyy HH:mm:ss}\n" +
            $"Son 200 satırdaki hata: {hatalar.Count}" +
            (hatalar.Count > 0 ? "\n\n" + string.Join("\n", hatalar.TakeLast(10)) : string.Empty);

        if (hatalar.Count > 0)
            return KontrolSonucu.Uyari("Son Hata Kayıtları", "Günlükler",
                $"Son kayıtlarda {hatalar.Count} hata satırı var.", detay);

        return KontrolSonucu.Basarili("Son Hata Kayıtları", "Günlükler",
            "Son kayıtlarda hata yok.", detay);
    }
}
