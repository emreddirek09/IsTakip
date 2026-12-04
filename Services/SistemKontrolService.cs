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
///
/// Kullanıcıya gösterilen tüm metinler DilService.Cevir üzerinden geçirilir;
/// dinamik değerler {0}, {1} ... yer tutucularıyla verilir.
/// </summary>
public class SistemKontrolService
{
    private static readonly string[] BeklenenRoller =
    {
        Enum.RoleEnum.Admin.ToString(),
        Enum.RoleEnum.Staff.ToString(),
        Enum.RoleEnum.Employe.ToString()
    };

    private static string Tr(string anahtar) => DilService.Cevir(anahtar);

    public async Task<SistemKontrolRaporu> KontrolleriCalistirAsync()
    {
        var rapor = new SistemKontrolRaporu();

        string veritabani = Tr("Veritabanı");
        string servis = Tr("Servis");

        await Ekle(rapor, veritabani, SaglayiciKontrolu, Tr("Sağlayıcı Yapılandırması"));
        await Ekle(rapor, veritabani, BaglantiKontrolu, Tr("Veritabanı Bağlantısı"));
        await Ekle(rapor, veritabani, SqliteDosyaKontrolu, Tr("SQLite Dosyası"));
        await Ekle(rapor, veritabani, TabloKontrolu, Tr("Tablolar"));
        await Ekle(rapor, veritabani, MigrationKontrolu, Tr("Migration Durumu"));
        await Ekle(rapor, veritabani, VarsayilanKayitKontrolu, Tr("Varsayılan Kayıtlar"));
        await Ekle(rapor, servis, GelirServisiKontrolu, Tr("Gelir Servisi"));
        await Ekle(rapor, servis, GiderServisiKontrolu, Tr("Gider Servisi"));
        await Ekle(rapor, servis, KullaniciRolKontrolu, Tr("Kullanıcı / Rol İlişkileri"));
        await Ekle(rapor, servis, LisansKontrolu, Tr("Lisans Durumu"));
        Ekle(rapor, UygulamaKontrolu());
        Ekle(rapor, GunlukKontrolu());
        Ekle(rapor, YedekKontrolu());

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
                DilService.Cevir("Kontrol çalıştırılamadı: {0}", ex.Message), ex.ToString()));
        }
    }

    // =========================================================
    // VERİTABANI
    // =========================================================

    private static Task<KontrolSonucu> SaglayiciKontrolu()
    {
        DbConfiguration.Baslat();

        string ad = VeritabaniAyarlari.Saglayici.ToString();

        // Hedefin nereden geldiğini göster: .env parçalı tanımı mı, yoksa
        // ortam değişkenindeki tam bağlantı dizesi mi? Parola hiçbir zaman yazılmaz.
        string hedef;

        if (VeritabaniAyarlari.SqliteMi)
        {
            hedef = VeritabaniAyarlari.DosyaYolu;
        }
        else if (!string.IsNullOrWhiteSpace(DbConfiguration.GetDeger("ISTAKIP_DB_SERVER")))
        {
            hedef = DilService.Cevir("{0} (sunucu) / {1} (veritabanı) — .env",
                DbConfiguration.GetDeger("ISTAKIP_DB_SERVER"),
                DbConfiguration.GetDeger("ISTAKIP_DB_NAME") ?? "-");
        }
        else
        {
            hedef = "ConnectionStrings__IsTakipDb (ortam değişkeni)";
        }

        return Task.FromResult(KontrolSonucu.Bilgi(
            Tr("Sağlayıcı Yapılandırması"), Tr("Veritabanı"),
            DilService.Cevir("Aktif sağlayıcı: {0}", ad),
            DilService.Cevir("Sağlayıcı: {0}\nHedef: {1}\nAyar anahtarı: {2}",
                ad, hedef, VeritabaniAyarlari.SaglayiciAnahtari)));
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
            ? KontrolSonucu.Basarili(Tr("Veritabanı Bağlantısı"), Tr("Veritabanı"),
                DilService.Cevir("Bağlantı kuruldu ({0} ms)", sw.ElapsedMilliseconds),
                DilService.Cevir("Hedef: {0}\nSağlayıcı: {1}\nSüre: {2} ms",
                    hedef, VeritabaniAyarlari.Saglayici, sw.ElapsedMilliseconds))
            : KontrolSonucu.Hata(Tr("Veritabanı Bağlantısı"), Tr("Veritabanı"),
                Tr("Veritabanına bağlanılamadı."),
                DilService.Cevir("Hedef: {0}\nSağlayıcı: {1}",
                    hedef, VeritabaniAyarlari.Saglayici));
    }

    private static Task<KontrolSonucu> SqliteDosyaKontrolu()
    {
        if (!VeritabaniAyarlari.SqliteMi)
        {
            return Task.FromResult(KontrolSonucu.Bilgi(
                Tr("SQLite Dosyası"), Tr("Veritabanı"),
                Tr("SQLite kullanılmıyor."),
                DilService.Cevir("Aktif sağlayıcı: {0}", VeritabaniAyarlari.Saglayici)));
        }

        string yol = VeritabaniAyarlari.DosyaYolu;
        string wal = yol + "-wal";
        string shm = yol + "-shm";

        if (!File.Exists(yol))
        {
            return Task.FromResult(KontrolSonucu.Hata(
                Tr("SQLite Dosyası"), Tr("Veritabanı"),
                Tr("Veritabanı dosyası bulunamadı."),
                DilService.Cevir("Beklenen yol: {0}", yol)));
        }

        var bilgi = new FileInfo(yol);
        long walBoyut = File.Exists(wal) ? new FileInfo(wal).Length : 0;

        string erisim;
        KontrolDurumu durum;

        try
        {
            using var stream = new FileStream(yol, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
            erisim = Tr("Dosya okuma/yazma erişimi doğrulandı.");
            durum = KontrolDurumu.Basarili;
        }
        catch (Exception ex)
        {
            erisim = DilService.Cevir("Dosya erişimi başarısız: {0}", ex.Message);
            durum = KontrolDurumu.Hata;
        }

        // WAL dosyası ana dosyadan büyükse veri henüz ana dosyaya işlenmemiş olabilir.
        if (durum == KontrolDurumu.Basarili && walBoyut > bilgi.Length)
        {
            durum = KontrolDurumu.Uyari;
            erisim += "\n" + Tr("WAL dosyası ana dosyadan büyük; yedek alırken .db-wal ve .db-shm dosyalarını da kopyalayın.");
        }

        string detay = DilService.Cevir(
            "Dosya: {0}\nBoyut: {1} KB\nSon değişiklik: {2}\nWAL boyutu: {3} KB\nSHM: {4}\n{5}",
            yol,
            (bilgi.Length / 1024.0).ToString("0.0"),
            bilgi.LastWriteTime.ToString("dd.MM.yyyy HH:mm:ss"),
            (walBoyut / 1024.0).ToString("0.0"),
            Tr(File.Exists(shm) ? "var" : "yok"),
            erisim);

        string mesaj = durum == KontrolDurumu.Basarili
            ? DilService.Cevir("Dosya erişilebilir ({0} KB)", (bilgi.Length / 1024.0).ToString("0.0"))
            : Tr("Dosya erişilebilir ancak dikkat edilmesi gereken durum var.");

        return Task.FromResult(new KontrolSonucu
        {
            Baslik = Tr("SQLite Dosyası"),
            Kategori = Tr("Veritabanı"),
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

        string detay = DilService.Cevir(
            "Beklenen tablo: {0}\nMevcut tablo: {1}\nEksik: {2}\nModel dışı: {3}",
            beklenen.Count,
            mevcut.Count,
            eksik.Count == 0 ? Tr("yok") : string.Join(", ", eksik),
            fazla.Count == 0 ? Tr("yok") : string.Join(", ", fazla));

        if (eksik.Count > 0)
            return KontrolSonucu.Hata(Tr("Tablolar"), Tr("Veritabanı"),
                DilService.Cevir("{0} tablo eksik: {1}", eksik.Count, string.Join(", ", eksik)), detay);

        if (fazla.Count > 0)
            return KontrolSonucu.Uyari(Tr("Tablolar"), Tr("Veritabanı"),
                DilService.Cevir("{0} model dışı tablo var: {1}", fazla.Count, string.Join(", ", fazla)), detay);

        return KontrolSonucu.Basarili(Tr("Tablolar"), Tr("Veritabanı"),
            DilService.Cevir("Tüm tablolar mevcut ({0})", mevcut.Count), detay);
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
            DilService.Cevir("Uygulanmış migration tanımı: {0}\nBekleyen migration: {1}",
                migrationlar.Count, bekleyen.Count) +
            (bekleyen.Count > 0 ? "\n" + string.Join("\n", bekleyen) : string.Empty);

        if (migrationlar.Count == 0)
        {
            return KontrolSonucu.Uyari(Tr("Migration Durumu"), Tr("Veritabanı"),
                Tr("Migration tanımı yok; şema EnsureCreated ile oluşturuluyor."), detay);
        }

        if (bekleyen.Count > 0)
        {
            return KontrolSonucu.Hata(Tr("Migration Durumu"), Tr("Veritabanı"),
                DilService.Cevir("{0} migration uygulanmamış.", bekleyen.Count), detay);
        }

        return KontrolSonucu.Basarili(Tr("Migration Durumu"), Tr("Veritabanı"),
            Tr("Tüm migration'lar uygulanmış."), detay);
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

        if (eksikRoller.Count > 0) uyarilar.Add(DilService.Cevir("Eksik rol: {0}", string.Join(", ", eksikRoller)));
        if (odemeTipi == 0) uyarilar.Add(Tr("Ödeme tipi tanımlı değil."));
        if (kullanici == 0) uyarilar.Add(Tr("Kullanıcı yok."));
        if (gelirTuru == 0) uyarilar.Add(Tr("Gelir türü tanımlı değil."));
        if (giderKategori == 0) uyarilar.Add(Tr("Gider kategorisi tanımlı değil."));

        string detay = DilService.Cevir(
            "Roller: {0}\nKullanıcı: {1}\nÖdeme tipi: {2}\nGelir türü: {3}\nGider kategorisi: {4}",
            string.Join(", ", roller), kullanici, odemeTipi, gelirTuru, giderKategori);

        if (eksikRoller.Count > 0 || kullanici == 0)
            return KontrolSonucu.Hata(Tr("Varsayılan Kayıtlar"), Tr("Veritabanı"),
                string.Join(" · ", uyarilar), detay);

        if (uyarilar.Count > 0)
            return KontrolSonucu.Uyari(Tr("Varsayılan Kayıtlar"), Tr("Veritabanı"),
                string.Join(" · ", uyarilar), detay);

        return KontrolSonucu.Basarili(Tr("Varsayılan Kayıtlar"), Tr("Veritabanı"),
            Tr("Roller ve temel tanımlar tam."), detay);
    }

    // =========================================================
    // SERVİSLER
    // =========================================================

    private static async Task<KontrolSonucu> GelirServisiKontrolu()
    {
        using var context = DbContextFactory.Olustur();

        int adet = await context.Gelirler.CountAsync();

        // Servisler artık kendi context'lerini yönetir; dispose gerekmez.
        decimal toplam = await new GelirService().TumGelir();

        return KontrolSonucu.Basarili(Tr("Gelir Servisi"), Tr("Servis"),
            DilService.Cevir("Çalışıyor · {0} kayıt", adet),
            DilService.Cevir("Gelir kaydı: {0}\nToplam tutar: {1} ₺", adet, toplam.ToString("N2")));
    }

    private static async Task<KontrolSonucu> GiderServisiKontrolu()
    {
        using var context = DbContextFactory.Olustur();

        int adet = await context.Giderler.CountAsync();

        decimal toplam = await new GiderService().GetTotalGider();

        return KontrolSonucu.Basarili(Tr("Gider Servisi"), Tr("Servis"),
            DilService.Cevir("Çalışıyor · {0} kayıt", adet),
            DilService.Cevir("Gider kaydı: {0}\nToplam tutar: {1} ₺", adet, toplam.ToString("N2")));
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

        string detay = DilService.Cevir(
            "Kullanıcı: {0} (aktif {1})\nRol: {2}\nRol ataması: {3}\nRolsüz kullanıcı: {4}\nKullanılmayan rol: {5}",
            kullanici,
            aktif,
            rol,
            atama,
            rolsuz.Count == 0 ? Tr("yok") : string.Join(", ", rolsuz),
            kullanilmayan.Count == 0 ? Tr("yok") : string.Join(", ", kullanilmayan));

        if (rolsuz.Count > 0)
            return KontrolSonucu.Hata(Tr("Kullanıcı / Rol İlişkileri"), Tr("Servis"),
                DilService.Cevir("{0} kullanıcının rolü yok.", rolsuz.Count), detay);

        if (kullanilmayan.Count > 0)
            return KontrolSonucu.Uyari(Tr("Kullanıcı / Rol İlişkileri"), Tr("Servis"),
                DilService.Cevir("{0} rol hiçbir kullanıcıya atanmamış.", kullanilmayan.Count), detay);

        return KontrolSonucu.Basarili(Tr("Kullanıcı / Rol İlişkileri"), Tr("Servis"),
            DilService.Cevir("{0} kullanıcı, {1} rol tutarlı.", kullanici, rol), detay);
    }

    private static async Task<KontrolSonucu> LisansKontrolu()
    {
        using var context = DbContextFactory.Olustur();

        var lisans = await context.Lisanslar.FirstOrDefaultAsync();

        if (lisans == null)
            return KontrolSonucu.Hata(Tr("Lisans Durumu"), Tr("Servis"),
                Tr("Lisans kaydı bulunamadı."), Tr("Lisanslar tablosu boş."));

        int kalanGun = (lisans.ExpirationDate.Date - DateTime.Today).Days;

        string detay = DilService.Cevir(
            "Lisans anahtarı: {0}\nAktif: {1}\nBitiş: {2}\nKalan gün: {3}\nOluşturma: {4}",
            lisans.LisansKey,
            Tr(lisans.IsActive ? "evet" : "hayır"),
            lisans.ExpirationDate.ToString("dd.MM.yyyy HH:mm"),
            kalanGun,
            lisans.CreatedDate.ToString("dd.MM.yyyy HH:mm"));

        if (!lisans.IsActive)
            return KontrolSonucu.Hata(Tr("Lisans Durumu"), Tr("Servis"), Tr("Lisans pasif."), detay);

        if (kalanGun < 0)
            return KontrolSonucu.Hata(Tr("Lisans Durumu"), Tr("Servis"), Tr("Lisans süresi dolmuş."), detay);

        if (kalanGun <= 30)
            return KontrolSonucu.Uyari(Tr("Lisans Durumu"), Tr("Servis"),
                DilService.Cevir("Lisansın bitmesine {0} gün kaldı.", kalanGun), detay);

        return KontrolSonucu.Basarili(Tr("Lisans Durumu"), Tr("Servis"),
            DilService.Cevir("Lisans geçerli ({0} gün).", kalanGun), detay);
    }

    // =========================================================
    // YEDEKLER
    // =========================================================

    /// <summary>
    /// Haftalık otomatik yedeklerin durumu: klasör, son yedek, sıklık ve boyut.
    /// Yedek almaz, yalnızca mevcut dosyaları okur.
    /// </summary>
    private static KontrolSonucu YedekKontrolu()
    {
        string baslik = Tr("Haftalık Yedekler");
        string kategori = Tr("Yedekler");

        if (!Yedekleme.Etkin)
        {
            return KontrolSonucu.Bilgi(baslik, kategori,
                Tr("Otomatik yedekleme kapalı."),
                DilService.Cevir("Ayar: {0} = false\nKlasör: {1}",
                    DbConfiguration.EnvYedekEtkin, Yedekleme.Klasor));
        }

        string klasor = Yedekleme.Klasor;
        var yedekler = Yedekleme.MevcutYedekler();
        long toplamBoyut = yedekler.Sum(y => y.Boyut);

        string detay = DilService.Cevir(
            "Klasör: {0}\nYedek sayısı: {1}\nToplam boyut: {2} MB\nSaklanan üst sınır: {3}\nAralık: {4} gün",
            klasor,
            yedekler.Count,
            (toplamBoyut / (1024.0 * 1024.0)).ToString("0.00"),
            Yedekleme.SaklananYedekSayisi,
            (int)Yedekleme.Aralik.TotalDays);

        if (yedekler.Count == 0)
        {
            if (!Directory.Exists(klasor))
            {
                return KontrolSonucu.Uyari(baslik, kategori,
                    Tr("Yedek klasörü henüz oluşmamış."), detay);
            }

            return KontrolSonucu.Uyari(baslik, kategori,
                Tr("Henüz yedek alınmamış."), detay);
        }

        YedekDosyasi son = yedekler[0];
        int gecenGun = (int)(DateTime.Now - son.Zaman).TotalDays;

        detay += DilService.Cevir(
            "\n\nEn yeni yedek: {0}\nBoyut: {1} KB\nAlındığı zaman: {2}\nGeçen gün: {3}\nSonraki yedek: {4}",
            son.Ad,
            (son.Boyut / 1024.0).ToString("0.0"),
            son.Zaman.ToString("dd.MM.yyyy HH:mm:ss"),
            gecenGun,
            Yedekleme.SonrakiYedekZamani()?.ToString("dd.MM.yyyy HH:mm") ?? "-");

        if (gecenGun >= (int)Yedekleme.Aralik.TotalDays)
        {
            return KontrolSonucu.Uyari(baslik, kategori,
                DilService.Cevir("Son yedek {0} gün önce alınmış; bu açılışta yenisi alınmalı.", gecenGun),
                detay);
        }

        return KontrolSonucu.Basarili(baslik, kategori,
            DilService.Cevir("Yedek güncel ({0} gün önce).", gecenGun), detay);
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
            uyarilar.Add(Tr("Assembly dosyası diskte bulunamadı (tek dosya yayını olabilir)."));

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
            sorunlar.Add(DilService.Cevir("Veri klasörüne yazılamıyor: {0}", ex.Message));
        }

        string detay = DilService.Cevir(
            "Sürüm: {0}\nYapılandırma: {1}\nHedef çerçeve: {2}\nÇalışma ortamı: {3}\nMimari: {4}\nBaşlangıç klasörü: {5}\nExecutive: {6}\nVeri klasörü: {7} (yazılabilir: {8})",
            assembly.GetName().Version,
            yapilandirma,
            AppContext.TargetFrameworkName,
            RuntimeInformation.FrameworkDescription,
            RuntimeInformation.ProcessArchitecture,
            AppContext.BaseDirectory,
            Environment.ProcessPath,
            VeritabaniAyarlari.Klasor,
            Tr(appDataYazilabilir ? "evet" : "hayır")) +
            (dosya != null && dosya.Exists
                ? DilService.Cevir("\nDerleme zamanı: {0}\nAssembly boyutu: {1} KB",
                    dosya.LastWriteTime.ToString("dd.MM.yyyy HH:mm"),
                    (dosya.Length / 1024).ToString("N0"))
                : string.Empty);

        if (sorunlar.Count > 0)
            return KontrolSonucu.Hata(Tr("Uygulama / Derleme"), Tr("Uygulama"),
                string.Join(" · ", sorunlar), detay);

        if (uyarilar.Count > 0)
            return KontrolSonucu.Uyari(Tr("Uygulama / Derleme"), Tr("Uygulama"),
                string.Join(" · ", uyarilar), detay);

        return KontrolSonucu.Basarili(Tr("Uygulama / Derleme"), Tr("Uygulama"),
            DilService.Cevir("Sürüm {0} · {1}", assembly.GetName().Version, yapilandirma), detay);
    }

    private static KontrolSonucu GunlukKontrolu()
    {
        string klasor = Loglama.LogKlasoru;

        if (!Directory.Exists(klasor))
            return KontrolSonucu.Bilgi(Tr("Son Hata Kayıtları"), Tr("Günlükler"),
                Tr("Henüz günlük dosyası oluşmamış."), DilService.Cevir("Klasör: {0}", klasor));

        var dosya = new DirectoryInfo(klasor)
            .GetFiles("istakip-*.log")
            .OrderByDescending(f => f.LastWriteTime)
            .FirstOrDefault();

        if (dosya == null)
            return KontrolSonucu.Bilgi(Tr("Son Hata Kayıtları"), Tr("Günlükler"),
                Tr("Henüz günlük dosyası oluşmamış."), DilService.Cevir("Klasör: {0}", klasor));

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

        string detay = DilService.Cevir(
            "Dosya: {0}\nBoyut: {1} KB\nSon yazma: {2}\nSon 200 satırdaki hata: {3}",
            dosya.Name,
            (dosya.Length / 1024.0).ToString("0.0"),
            dosya.LastWriteTime.ToString("dd.MM.yyyy HH:mm:ss"),
            hatalar.Count) +
            (hatalar.Count > 0 ? "\n\n" + string.Join("\n", hatalar.TakeLast(10)) : string.Empty);

        if (hatalar.Count > 0)
            return KontrolSonucu.Uyari(Tr("Son Hata Kayıtları"), Tr("Günlükler"),
                DilService.Cevir("Son kayıtlarda {0} hata satırı var.", hatalar.Count), detay);

        return KontrolSonucu.Basarili(Tr("Son Hata Kayıtları"), Tr("Günlükler"),
            Tr("Son kayıtlarda hata yok."), detay);
    }
}
