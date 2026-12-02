using IsTakip.Context;
using IsTakip.Entities;
using Krypton.Toolkit;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace IsTakip.Services;

/// <summary>
/// Uygulama genelindeki çeviri motoru.
///
/// Tasarım:
/// - Diller ve çeviriler veritabanında tutulur (<c>Diller</c>, <c>Ceviriler</c>).
/// - Yeni dil eklemek kod değişikliği gerektirmez; <see cref="DilEkle"/> veya doğrudan
///   veritabanı kaydı yeterlidir.
/// - Anahtar = Türkçe kaynak metin. Böylece mevcut form tasarımlarındaki metinler
///   hiç değiştirilmeden çevrilebilir.
/// - Tüm çeviriler bellekte önbelleğe alınır; arayüz çizilirken veritabanına gidilmez.
/// </summary>
public static class DilService
{
    public const string VarsayilanDil = "tr-TR";

    // dilKodu -> (anahtar -> metin)
    private static Dictionary<string, Dictionary<string, string>> _ceviriler =
        new(StringComparer.OrdinalIgnoreCase);

    private static List<Dil> _diller = new();

    /// <summary>Bir kontrolün ilk (tasarımdaki) metni. Tekrar çeviride kaynak kaybolmasın diye tutulur.</summary>
    private static readonly ConditionalWeakTable<object, string> _orijinalMetinler = new();

    /// <summary>
    /// Çalışma zamanında sayı/tarihle dolan kontroller. Metinleri kullanıcıya
    /// gösterilmek üzere üretildiğinden çeviri anahtarı olarak kaydedilmez.
    /// </summary>
    private static readonly HashSet<string> _dinamikKontroller = new(StringComparer.OrdinalIgnoreCase)
    {
        "lblDate", "lblSayi", "lblOzet", "lblToplamKayit", "lblSayfaBilgi",
        "lblPinHint", "lblUser", "lblFootServer"
    };

    private static bool _baslatildi;

    private static readonly CultureInfo TrKultur = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>
    /// Anahtar karşılaştırması Türkçe kurallarına göre yapılır.
    /// SQL Server'ın Turkish collation'ı "SİL" ile "Sil"i aynı kabul eder;
    /// C# tarafında da aynı davranış için anahtarlar Türkçe büyük harfe çevrilir.
    /// </summary>
    private static string AnahtarNormalize(string anahtar) => anahtar.ToUpper(TrKultur);

    /// <summary>Dil değiştiğinde tetiklenir; açık formlar kendini yeniler.</summary>
    public static event EventHandler? DilDegisti;

    /// <summary>
    /// Dil listesi değiştiğinde (ekleme, silme, kod/ad güncelleme, aktiflik, varsayılan)
    /// tetiklenir. Açık ekranlar sütun ve seçim listelerini tazeler.
    /// </summary>
    public static event EventHandler? DillerDegisti;

    public static string AktifDilKodu { get; private set; } = VarsayilanDil;

    public static bool IngilizceMi =>
        string.Equals(AktifDilKodu, "en-US", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Dilleri ve çevirileri veritabanından yükler. Uygulama açılışında bir kez çağrılır.
    /// Veritabanına erişilemezse sessizce Türkçe ile devam eder.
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
            using var context = DbContextFactory.Olustur();

            _diller = context.Diller
                .AsNoTracking()
                .OrderBy(d => d.Sira)
                .ThenBy(d => d.Ad)
                .ToList();

            if (_diller.Count == 0)
            {
                // İlk çalıştırma: iki dil tanımlanır.
                _diller = new List<Dil>
                {
                    new() { Kod = "tr-TR", Ad = "Türkçe", IsActive = true, IsDefault = true, Sira = 1 },
                    new() { Kod = "en-US", Ad = "English", IsActive = true, IsDefault = false, Sira = 2 }
                };

                context.Diller.AddRange(_diller);
                context.SaveChanges();
                Log.Information("Varsayılan diller oluşturuldu: tr-TR, en-US");
            }

            CevirileriYukle(context);
            BaslangicCevirileriniEkle(context);

            AktifDilKodu = _diller.FirstOrDefault(d => d.IsDefault)?.Kod ?? VarsayilanDil;

            Log.Information("Dil motoru hazır. Aktif dil: {Dil} | Tanımlı dil: {Adet} | Çeviri: {CeviriAdet}",
                AktifDilKodu, _diller.Count, _ceviriler.Values.Sum(v => v.Count));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Dil motoru başlatılamadı; Türkçe ile devam ediliyor.");

            // Veritabanı henüz hazır değilse (ilk kurulum) sonra yeniden denensin.
            _baslatildi = false;
        }
    }

    /// <summary>
    /// Uygulamayla gelen başlangıç çevirilerini bir kez yazar.
    /// Var olan kayıtların üzerine yazmaz; kullanıcı düzenlemeleri korunur.
    /// </summary>
    /// Uygulamayla gelen başlangıç çevirilerini bir kez yazar.
    /// Var olan kayıtların üzerine yazmaz; kullanıcı düzenlemeleri korunur.
    ///
    /// "Yoksa ekle" kontrolü veritabanında yapılır: SQL Server'ın Turkish collation'ı
    /// "TEMİZLE" ile "Temizle"yi aynı kabul ederken C# tarafındaki OrdinalIgnoreCase
    /// etmez. Aksi halde mükerrer anahtar hatası alınır.
    /// </summary>
    private static void BaslangicCevirileriniEkle(IsTakipDbContext context)
    {
        string sql = VeritabaniAyarlari.SqliteMi
            ? "INSERT INTO \"Ceviriler\" (\"Anahtar\", \"DilKodu\", \"Metin\", \"GuncellenmeTarihi\") " +
              "SELECT {0}, {1}, {2}, {3} " +
              "WHERE NOT EXISTS (SELECT 1 FROM \"Ceviriler\" WHERE \"Anahtar\" = {0} AND \"DilKodu\" = {1}s);"
            : "INSERT INTO [Ceviriler] ([Anahtar], [DilKodu], [Metin], [GuncellenmeTarihi]) " +
              "SELECT {0}, {1}, {2}, {3} " +
              "WHERE NOT EXISTS (SELECT 1 FROM [Ceviriler] WHERE [Anahtar] = {0} AND [DilKodu] = {1});";

        // SQLite için aynı metin (parametre yer tutucuları aynı).
        sql = sql.Replace("{1}s", "{1}");

        int eklenen = 0;

        try
        {
            foreach (var (anahtar, metin) in DilCevirileri.Ingilizce)
            {
                eklenen += context.Database.ExecuteSqlRaw(sql, anahtar, VarsayilanDil, anahtar, DateTime.Now);
                eklenen += context.Database.ExecuteSqlRaw(sql, anahtar, "en-US", metin, DateTime.Now);
            }

            if (eklenen > 0)
            {
                Log.Information("{Adet} başlangıç çevirisi eklendi.", eklenen);
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Başlangıç çevirileri yazılamadı; mevcut kayıtlarla devam ediliyor.");
        }
        finally
        {
            // Her durumda bellekteki önbellek veritabanıyla eşitlenir.
            CevirileriYukle(context);
        }
    }

    private static void CevirileriYukle(IsTakipDbContext context)
    {
        var kayitlar = context.Ceviriler.AsNoTracking().ToList();

        _ceviriler = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        foreach (var kayit in kayitlar)
        {
            if (!_ceviriler.TryGetValue(kayit.DilKodu, out var sozluk))
            {
                sozluk = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                _ceviriler[kayit.DilKodu] = sozluk;
            }

            if (!string.IsNullOrWhiteSpace(kayit.Metin))
            {
                sozluk[AnahtarNormalize(kayit.Anahtar)] = kayit.Metin;
            }
        }
    }

    // =========================================================
    // ÇEVİRİ
    // =========================================================

    /// <summary>
    /// Metni aktif dile çevirir. Anahtar bulunamazsa metnin kendisi döner.
    /// </summary>
    public static string Cevir(string? anahtar)
    {
        if (string.IsNullOrWhiteSpace(anahtar))
        {
            return anahtar ?? string.Empty;
        }

        if (string.Equals(AktifDilKodu, VarsayilanDil, StringComparison.OrdinalIgnoreCase))
        {
            return anahtar;
        }

        return _ceviriler.TryGetValue(AktifDilKodu, out var sozluk) &&
               sozluk.TryGetValue(AnahtarNormalize(anahtar), out var ceviri) &&
               !string.IsNullOrWhiteSpace(ceviri)
            ? ceviri
            : anahtar;
    }

    /// <summary>
    /// Biçimlendirmeli çeviri: <c>Cevir("Kalan deneme: {0}", kalan)</c>.
    /// </summary>
    public static string Cevir(string anahtar, params object?[] args)
    {
        string sablon = Cevir(anahtar);

        try
        {
            return string.Format(sablon, args);
        }
        catch (FormatException)
        {
            // Çevirmen süslü parantezleri bozmuş olabilir; ham metni döndür.
            return sablon;
        }
    }

    // =========================================================
    // DİLLER
    // =========================================================

    public static IReadOnlyList<Dil> DilleriGetir()
    {
        return _diller.Where(d => d.IsActive).OrderBy(d => d.Sira).ThenBy(d => d.Ad).ToList();
    }

    public static IReadOnlyList<Dil> TumDilleriGetir() => _diller.OrderBy(d => d.Sira).ToList();

    public static Dil? DilGetir(string kod)
    {
        return _diller.FirstOrDefault(d => string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Aktif dili değiştirir ve tercihi veritabanına yazar; böylece uygulama
    /// yeniden açıldığında aynı dil kullanılır.
    /// </summary>
    public static bool DilDegistir(string kod)
    {
        var dil = DilGetir(kod);

        if (dil is null || !dil.IsActive)
        {
            return false;
        }

        if (string.Equals(AktifDilKodu, dil.Kod, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        try
        {
            using var context = DbContextFactory.Olustur();

            foreach (var kayit in context.Diller)
            {
                kayit.IsDefault = string.Equals(kayit.Kod, dil.Kod, StringComparison.OrdinalIgnoreCase);
            }

            context.SaveChanges();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Dil tercihi kaydedilemedi: {Dil}", kod);
            return false;
        }

        foreach (var kayit in _diller)
        {
            kayit.IsDefault = string.Equals(kayit.Kod, dil.Kod, StringComparison.OrdinalIgnoreCase);
        }

        AktifDilKodu = dil.Kod;

        Log.Information("Arayüz dili değiştirildi: {Dil}", dil.Ad);
        DilDegisti?.Invoke(null, EventArgs.Empty);

        return true;
    }

    /// <summary>
    /// Yeni dil ekler. <paramref name="kaynakDildenKopyala"/> true ise mevcut çeviriler
    /// yeni dile kopyalanır; çevirmen sonra üzerinden geçer.
    /// </summary>
    public static (bool Basarili, string Mesaj) DilEkle(
        string kod,
        string ad,
        bool kaynakDildenKopyala = true)
    {
        kod = (kod ?? string.Empty).Trim();
        ad = (ad ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(kod) || kod.Length > 10)
        {
            return (false, "Dil kodu 1-10 karakter olmalı (örn. fr-FR).");
        }

        if (string.IsNullOrWhiteSpace(ad))
        {
            return (false, "Dil adı boş olamaz.");
        }

        if (!kod.Contains('-'))
        {
            return (false, "Dil kodu bölge içermeli (örn. fr-FR, ja-JP).");
        }

        if (DilGetir(kod) is not null)
        {
            return (false, Cevir("'{0}' dil kodu zaten tanımlı.", kod));
        }

        try
        {
            using var context = DbContextFactory.Olustur();

            var dil = new Dil
            {
                Kod = kod,
                Ad = ad,
                IsActive = true,
                IsDefault = false,
                Sira = (_diller.Count == 0 ? 0 : _diller.Max(d => d.Sira)) + 1
            };

            context.Diller.Add(dil);

            if (kaynakDildenKopyala)
            {
                string kaynak = AktifDilKodu;

                var kaynaklar = context.Ceviriler
                    .AsNoTracking()
                    .Where(c => c.DilKodu == kaynak)
                    .ToList();

                foreach (var k in kaynaklar)
                {
                    context.Ceviriler.Add(new Ceviri
                    {
                        Anahtar = k.Anahtar,
                        DilKodu = kod,
                        Metin = k.Metin,
                        GuncellenmeTarihi = DateTime.Now
                    });
                }
            }

            context.SaveChanges();

            _diller.Add(dil);
            _ceviriler[kod] = kaynakDildenKopyala
                ? new Dictionary<string, string>(_ceviriler.GetValueOrDefault(AktifDilKodu) ?? new(), StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            Log.Information("Yeni dil eklendi: {Kod} ({Ad})", kod, ad);
            DillerDegisti?.Invoke(null, EventArgs.Empty);
            return (true, $"'{ad}' dili eklendi.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Dil eklenemedi: {Kod}", kod);
            return (false, Cevir("Dil eklenemedi."));
        }
    }

    // =========================================================
    // DİL YÖNETİMİ (Ayarlar ekranı)
    // =========================================================

    /// <summary>
    /// Var olan dili günceller. Dil kodu değişirse ilişkili tüm çeviri kayıtları
    /// aynı transaction içinde yeni koda taşınır; yetim kayıt kalmaz.
    /// </summary>
    public static (bool Basarili, string Mesaj) DilGuncelle(string eskiKod, string yeniKod, string yeniAd)
    {
        eskiKod = (eskiKod ?? string.Empty).Trim();
        yeniKod = (yeniKod ?? string.Empty).Trim();
        yeniAd = (yeniAd ?? string.Empty).Trim();

        var mevcut = DilGetir(eskiKod);

        if (mevcut is null)
        {
            return (false, "Güncellenecek dil bulunamadı.");
        }

        if (string.IsNullOrWhiteSpace(yeniAd))
        {
            return (false, "Dil adı boş olamaz.");
        }

        if (string.IsNullOrWhiteSpace(yeniKod) || yeniKod.Length > 10 || !yeniKod.Contains('-'))
        {
            return (false, "Dil kodu 1-10 karakter olmalı ve bölge içermeli (örn. de-DE).");
        }

        bool kodDegisti = !string.Equals(eskiKod, yeniKod, StringComparison.OrdinalIgnoreCase);

        if (kodDegisti && DilGetir(yeniKod) is not null)
        {
            return (false, Cevir("'{0}' dil kodu zaten kullanılıyor.", yeniKod));
        }

        try
        {
            using var context = DbContextFactory.Olustur();
            using var trx = context.Database.BeginTransaction();

            if (kodDegisti)
            {
                // Çeviri kayıtlarını yeni koda taşı (toplu güncelleme).
                context.Ceviriler
                    .Where(c => c.DilKodu == eskiKod)
                    .ExecuteUpdate(s => s.SetProperty(c => c.DilKodu, yeniKod));

                // Birincil anahtar değişimi EF'te desteklenmediği için sil + ekle.
                var kayit = context.Diller.FirstOrDefault(d => d.Kod == eskiKod);

                if (kayit is null)
                {
                    trx.Rollback();
                    return (false, "Dil kaydı bulunamadı.");
                }

                bool varsayilan = kayit.IsDefault;
                bool aktif = kayit.IsActive;
                int sira = kayit.Sira;

                context.Diller.Remove(kayit);
                context.SaveChanges();

                context.Diller.Add(new Dil
                {
                    Kod = yeniKod,
                    Ad = yeniAd,
                    IsActive = aktif,
                    IsDefault = varsayilan,
                    Sira = sira,
                    SagdanSola = mevcut.SagdanSola
                });
            }
            else
            {
                var kayit = context.Diller.First(d => d.Kod == eskiKod);
                kayit.Ad = yeniAd;
            }

            context.SaveChanges();
            trx.Commit();

            if (kodDegisti && string.Equals(AktifDilKodu, eskiKod, StringComparison.OrdinalIgnoreCase))
            {
                AktifDilKodu = yeniKod;
            }

            OnbellegiYenile();

            Log.Information("Dil güncellendi: {Eski} → {Yeni} ({Ad})", eskiKod, yeniKod, yeniAd);
            DillerDegisti?.Invoke(null, EventArgs.Empty);
            return (true, Cevir("Dil güncellendi."));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Dil güncellenemedi: {Eski} → {Yeni}", eskiKod, yeniKod);
            return (false, Cevir("Dil güncellenemedi."));
        }
    }

    /// <summary>
    /// Dili ve tüm çevirilerini siler. Varsayılan dil, aktif dil ve
    /// son kalan aktif dil silinemez.
    /// </summary>
    public static (bool Basarili, string Mesaj) DilSil(string kod)
    {
        var dil = DilGetir(kod);

        if (dil is null)
        {
            return (false, "Silinecek dil bulunamadı.");
        }

        if (dil.IsDefault)
        {
            return (false, "Varsayılan dil silinemez. Önce başka bir dili varsayılan yapın.");
        }

        if (string.Equals(AktifDilKodu, dil.Kod, StringComparison.OrdinalIgnoreCase))
        {
            return (false, "Kullanımdaki dil silinemez. Önce başka bir dile geçin.");
        }

        if (_diller.Count(d => d.IsActive) <= 1)
        {
            return (false, "Son aktif dil silinemez.");
        }

        try
        {
            using var context = DbContextFactory.Olustur();
            using var trx = context.Database.BeginTransaction();

            context.Ceviriler
                .Where(c => c.DilKodu == dil.Kod)
                .ExecuteDelete();

            context.Diller
                .Where(d => d.Kod == dil.Kod)
                .ExecuteDelete();

            trx.Commit();

            OnbellegiYenile();

            Log.Information("Dil silindi: {Kod}", kod);
            DillerDegisti?.Invoke(null, EventArgs.Empty);
            return (true, Cevir("'{0}' dili ve çevirileri silindi.", dil.Ad));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Dil silinemedi: {Kod}", kod);
            return (false, Cevir("Dil silinemedi."));
        }
    }

    /// <summary>Varsayılan dili değiştirir (uygulama açılışında bu dil aktif olur).</summary>
    public static (bool Basarili, string Mesaj) DilVarsayilanYap(string kod)
    {
        var dil = DilGetir(kod);

        if (dil is null)
        {
            return (false, "Dil bulunamadı.");
        }

        if (!dil.IsActive)
        {
            return (false, "Pasif bir dil varsayılan yapılamaz. Önce aktifleştirin.");
        }

        try
        {
            using var context = DbContextFactory.Olustur();
            using var trx = context.Database.BeginTransaction();

            context.Diller.ExecuteUpdate(s => s.SetProperty(d => d.IsDefault, false));

            context.Diller
                .Where(d => d.Kod == dil.Kod)
                .ExecuteUpdate(s => s.SetProperty(d => d.IsDefault, true));

            trx.Commit();

            OnbellegiYenile();

            Log.Information("Varsayılan dil: {Kod}", kod);
            DillerDegisti?.Invoke(null, EventArgs.Empty);
            return (true, Cevir("'{0}' varsayılan dil yapıldı.", dil.Ad));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Varsayılan dil değiştirilemedi: {Kod}", kod);
            return (false, Cevir("Varsayılan dil değiştirilemedi."));
        }
    }

    /// <summary>
    /// Dili aktif/pasif yapar. Varsayılan dil ve kullanımdaki dil pasifleştirilemez.
    /// </summary>
    public static (bool Basarili, string Mesaj) DilDurumDegistir(string kod)
    {
        var dil = DilGetir(kod);

        if (dil is null)
        {
            return (false, "Dil bulunamadı.");
        }

        if (dil.IsActive)
        {
            if (dil.IsDefault)
            {
                return (false, "Varsayılan dil pasifleştirilemez.");
            }

            if (string.Equals(AktifDilKodu, dil.Kod, StringComparison.OrdinalIgnoreCase))
            {
                return (false, "Kullanımdaki dil pasifleştirilemez. Önce başka bir dile geçin.");
            }
        }

        try
        {
            using var context = DbContextFactory.Olustur();

            var kayit = context.Diller.First(d => d.Kod == dil.Kod);
            kayit.IsActive = !kayit.IsActive;
            context.SaveChanges();

            OnbellegiYenile();

            DillerDegisti?.Invoke(null, EventArgs.Empty);

            return (true, Cevir(kayit.IsActive ? "Dil aktifleştirildi." : "Dil pasifleştirildi."));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Dil durumu değiştirilemedi: {Kod}", kod);
            return (false, Cevir("Dil durumu değiştirilemedi."));
        }
    }

    // =========================================================
    // ÇEVİRİ YÖNETİMİ (Ayarlar ekranı)
    // =========================================================

    /// <summary>
    /// Grid için tüm çevirileri satır bazında döndürür:
    /// anahtar + her dilin karşılığı + son güncelleme tarihi.
    /// </summary>
    public static List<DTO.CeviriSatiriDto> CeviriTablosuGetir()
    {
        using var context = DbContextFactory.Olustur();

        var kayitlar = context.Ceviriler.AsNoTracking().ToList();

        var tablo = new Dictionary<string, DTO.CeviriSatiriDto>(StringComparer.OrdinalIgnoreCase);

        foreach (var kayit in kayitlar)
        {
            if (!tablo.TryGetValue(kayit.Anahtar, out var satir))
            {
                satir = new DTO.CeviriSatiriDto { Anahtar = kayit.Anahtar };
                tablo[kayit.Anahtar] = satir;
            }

            satir.Metinler[kayit.DilKodu] = kayit.Metin;

            if (satir.SonGuncelleme is null || kayit.GuncellenmeTarihi > satir.SonGuncelleme)
            {
                satir.SonGuncelleme = kayit.GuncellenmeTarihi;
            }
        }

        return tablo.Values.OrderBy(x => x.Anahtar, StringComparer.Create(TrKultur, true)).ToList();
    }

    /// <summary>
    /// Bir anahtarın birden fazla dildeki karşılığını tek transaction'da kaydeder.
    /// Kayıt yoksa oluşturur, varsa günceller.
    /// </summary>
    public static (bool Basarili, string Mesaj) CeviriKaydet(
        string anahtar,
        IReadOnlyDictionary<string, string> metinler)
    {
        anahtar = (anahtar ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(anahtar))
        {
            return (false, "Anahtar metin boş olamaz.");
        }

        if (metinler is null || metinler.Count == 0)
        {
            return (false, "Kaydedilecek çeviri yok.");
        }

        try
        {
            using var context = DbContextFactory.Olustur();
            using var trx = context.Database.BeginTransaction();

            var mevcutlar = context.Ceviriler
                .Where(c => c.Anahtar == anahtar)
                .ToDictionary(c => c.DilKodu, StringComparer.OrdinalIgnoreCase);

            foreach (var (dilKodu, metin) in metinler)
            {
                if (string.IsNullOrWhiteSpace(dilKodu))
                {
                    continue;
                }

                string deger = metin ?? string.Empty;

                if (mevcutlar.TryGetValue(dilKodu, out var kayit))
                {
                    kayit.Metin = deger;
                    kayit.GuncellenmeTarihi = DateTime.Now;
                }
                else
                {
                    context.Ceviriler.Add(new Ceviri
                    {
                        Anahtar = anahtar,
                        DilKodu = dilKodu,
                        Metin = deger,
                        GuncellenmeTarihi = DateTime.Now
                    });
                }
            }

            context.SaveChanges();
            trx.Commit();

            OnbellegiYenile();
            return (true, Cevir("Çeviri kaydedildi."));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Çeviri kaydedilemedi: {Anahtar}", anahtar);
            return (false, Cevir("Çeviri kaydedilemedi."));
        }
    }

    /// <summary>
    /// Türkçe kaynak metni (anahtarı) değiştirir; tüm dil kayıtları yeni anahtara taşınır.
    /// </summary>
    public static (bool Basarili, string Mesaj) CeviriAnahtarGuncelle(string eskiAnahtar, string yeniAnahtar)
    {
        eskiAnahtar = (eskiAnahtar ?? string.Empty).Trim();
        yeniAnahtar = (yeniAnahtar ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(yeniAnahtar))
        {
            return (false, "Yeni anahtar metin boş olamaz.");
        }

        if (string.Equals(eskiAnahtar, yeniAnahtar, StringComparison.Ordinal))
        {
            return (true, Cevir("Anahtar değişmedi."));
        }

        try
        {
            using var context = DbContextFactory.Olustur();
            using var trx = context.Database.BeginTransaction();

            if (context.Ceviriler.Any(c => c.Anahtar == eskiAnahtar) == false)
            {
                trx.Rollback();
                return (false, "Güncellenecek anahtar bulunamadı.");
            }

            // SQL Server Turkish collation'ı "SİL"/"Sil" ayrımını yapmadığı için
            // çakışma kontrolü de normalizasyon üzerinden yapılır.
            bool cakisma = context.Ceviriler
                .AsNoTracking()
                .Select(c => c.Anahtar)
                .ToList()
                .Any(a => !string.Equals(a, eskiAnahtar, StringComparison.Ordinal) &&
                          string.Equals(AnahtarNormalize(a), AnahtarNormalize(yeniAnahtar), StringComparison.Ordinal));

            if (cakisma)
            {
                trx.Rollback();
                return (false, Cevir("'{0}' anahtarı zaten kullanılıyor.", yeniAnahtar));
            }

            context.Ceviriler
                .Where(c => c.Anahtar == eskiAnahtar)
                .ExecuteUpdate(s => s
                    .SetProperty(c => c.Anahtar, yeniAnahtar)
                    .SetProperty(c => c.GuncellenmeTarihi, DateTime.Now));

            trx.Commit();

            OnbellegiYenile();
            return (true, Cevir("Anahtar güncellendi."));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Anahtar güncellenemedi: {Eski} → {Yeni}", eskiAnahtar, yeniAnahtar);
            return (false, Cevir("Anahtar güncellenemedi."));
        }
    }

    /// <summary>Bir anahtarın tüm dil kayıtlarını siler.</summary>
    public static (bool Basarili, string Mesaj) CeviriSil(string anahtar)
    {
        if (string.IsNullOrWhiteSpace(anahtar))
        {
            return (false, "Silinecek anahtar bulunamadı.");
        }

        try
        {
            using var context = DbContextFactory.Olustur();

            int adet = context.Ceviriler
                .Where(c => c.Anahtar == anahtar)
                .ExecuteDelete();

            OnbellegiYenile();

            return adet > 0
                ? (true, Cevir("Çeviri kayıtları silindi."))
                : (false, Cevir("Silinecek çeviri bulunamadı."));        }
        catch (Exception ex)
        {
            Log.Error(ex, "Çeviri silinemedi: {Anahtar}", anahtar);
            return (false, Cevir("Çeviri silinemedi."));
        }
    }

    /// <summary>
    /// Veritabanındaki dilleri ve çevirileri yeniden okur.
    /// Ayarlar ekranındaki değişikliklerin anında arayüze yansımasını sağlar.
    /// </summary>
    public static void OnbellegiYenile()
    {
        try
        {
            using var context = DbContextFactory.Olustur();

            _diller = context.Diller
                .AsNoTracking()
                .OrderBy(d => d.Sira)
                .ThenBy(d => d.Ad)
                .ToList();

            CevirileriYukle(context);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Dil önbelleği yenilenemedi.");
        }
    }

    // =========================================================
    // ÇEVİRİ KAYITLARI
    // =========================================================

    /// <summary>Belirtilen dildeki tüm çeviri kayıtlarını döndürür (anahtar sırasıyla).</summary>
    public static List<(string Anahtar, string Metin)> CevirileriGetir(string dilKodu)
    {
        if (_ceviriler.TryGetValue(dilKodu, out var sozluk))
        {
            return sozluk.Select(kv => (kv.Key, kv.Value)).OrderBy(x => x.Key).ToList();
        }

        return new List<(string, string)>();
    }

    /// <summary>
    /// Tek bir çeviriyi günceller; kayıt yoksa oluşturur.
    /// </summary>
    public static bool CeviriGuncelle(string anahtar, string dilKodu, string metin)
    {
        if (string.IsNullOrWhiteSpace(anahtar) || string.IsNullOrWhiteSpace(dilKodu))
        {
            return false;
        }

        metin ??= string.Empty;

        try
        {
            using var context = DbContextFactory.Olustur();

            var kayit = context.Ceviriler
                .FirstOrDefault(c => c.Anahtar == anahtar && c.DilKodu == dilKodu);

            if (kayit is null)
            {
                context.Ceviriler.Add(new Ceviri
                {
                    Anahtar = anahtar,
                    DilKodu = dilKodu,
                    Metin = metin,
                    GuncellenmeTarihi = DateTime.Now
                });
            }
            else
            {
                kayit.Metin = metin;
                kayit.GuncellenmeTarihi = DateTime.Now;
            }

            context.SaveChanges();

            if (!_ceviriler.TryGetValue(dilKodu, out var sozluk))
            {
                sozluk = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                _ceviriler[dilKodu] = sozluk;
            }

            if (string.IsNullOrWhiteSpace(metin))
            {
                sozluk.Remove(AnahtarNormalize(anahtar));
            }
            else
            {
                sozluk[AnahtarNormalize(anahtar)] = metin;
            }

            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Çeviri güncellenemedi: {Anahtar}/{Dil}", anahtar, dilKodu);
            return false;
        }
    }

    /// <summary>
    /// Arayüzde görülen ama veritabanında kaydı olmayan metinleri ekler.
    /// Yeni eklenen form metinlerinin çeviri listesine düşmesini sağlar.
    /// </summary>
    public static int EksikCevirileriKaydet(IEnumerable<string> anahtarlar)
    {
        var mevcut = _ceviriler.GetValueOrDefault(VarsayilanDil) ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var eklenecek = anahtarlar
            .Where(a => !string.IsNullOrWhiteSpace(a))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Where(a => !mevcut.ContainsKey(AnahtarNormalize(a)))
            .ToList();

        if (eklenecek.Count == 0)
        {
            return 0;
        }

        try
        {
            using var context = DbContextFactory.Olustur();

            foreach (var anahtar in eklenecek)
            {
                context.Ceviriler.Add(new Ceviri
                {
                    Anahtar = anahtar,
                    DilKodu = VarsayilanDil,
                    Metin = anahtar,
                    GuncellenmeTarihi = DateTime.Now
                });
            }

            context.SaveChanges();

            foreach (var anahtar in eklenecek)
            {
                mevcut[AnahtarNormalize(anahtar)] = anahtar;
            }

            Log.Information("{Adet} yeni arayüz metni çeviri tablosuna eklendi.", eklenecek.Count);
            return eklenecek.Count;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Eksik çeviriler kaydedilemedi.");
            return 0;
        }
    }

    // =========================================================
    // FORM ÇEVİRİSİ
    // =========================================================

    /// <summary>
    /// Bir formdaki (ve içindeki tüm kontrollerin) metinlerini aktif dile çevirir.
    /// İlk çağrıda kontrollerin tasarım metinleri saklanır; dil ileri geri
    /// değiştirildiğinde kaynak her zaman doğru kalır.
    /// </summary>
    public static void FormuCevir(Form form)
    {
        if (form is null)
        {
            return;
        }

        var anahtarlar = new List<string>();

        KontroluCevir(form, anahtarlar);

        // Formun kendi başlığı
        string baslik = OrijinalMetin(form, form.Text);
        if (!string.IsNullOrWhiteSpace(baslik) && AnahtarSayilirMi(form, baslik))
        {
            anahtarlar.Add(baslik);
            form.Text = Cevir(baslik);
        }

        if (anahtarlar.Count > 0)
        {
            EksikCevirileriKaydet(anahtarlar);
        }
    }

    private static void KontroluCevir(Control kontrol, List<string> anahtarlar)
    {
        switch (kontrol)
        {
            case KryptonLabel etiket:
                etiket.Values.Text = CevrilmisMetin(etiket, etiket.Values.Text, anahtarlar);
                BoyutAyarla(etiket);
                break;

            case KryptonButton buton:
                buton.Values.Text = CevrilmisMetin(buton, buton.Values.Text, anahtarlar);
                BoyutAyarla(buton);
                break;

            case KryptonCheckBox kutu:
                kutu.Values.Text = CevrilmisMetin(kutu, kutu.Values.Text, anahtarlar);
                break;

            case KryptonRadioButton radyo:
                radyo.Values.Text = CevrilmisMetin(radyo, radyo.Values.Text, anahtarlar);
                break;

            case KryptonGroupBox grup:
                grup.Values.Heading = CevrilmisMetin(grup, grup.Values.Heading, anahtarlar);
                break;

            case KryptonHeader baslik:
                baslik.Values.Heading = CevrilmisMetin(baslik, baslik.Values.Heading, anahtarlar);
                break;

            case KryptonDataGridView grid:
                foreach (DataGridViewColumn kolon in grid.Columns)
                {
                    string kaynak = OrijinalMetin(kolon, kolon.HeaderText);

                    if (string.IsNullOrWhiteSpace(kaynak) || !AnahtarSayilirMi(grid, kaynak))
                    {
                        continue;
                    }

                    anahtarlar.Add(kaynak);
                    kolon.HeaderText = Cevir(kaynak);
                }
                break;

            case TabControl sekmeler:
                foreach (TabPage sayfa in sekmeler.TabPages)
                {
                    string kaynak = OrijinalMetin(sayfa, sayfa.Text);
                    if (!string.IsNullOrWhiteSpace(kaynak))
                    {
                        anahtarlar.Add(kaynak);
                        sayfa.Text = Cevir(kaynak);
                    }
                }
                break;

            default:
                // DataGridView sütunları yukarıda işlendi; diğer standart kontroller.
                if (!(kontrol is DataGridView))
                {
                    string kaynak = OrijinalMetin(kontrol, kontrol.Text);
                    if (!string.IsNullOrWhiteSpace(kaynak) &&
                        kaynak != kontrol.Name &&
                        AnahtarSayilirMi(kontrol, kaynak))
                    {
                        anahtarlar.Add(kaynak);
                        kontrol.Text = Cevir(kaynak);
                    }
                }
                break;
        }

        foreach (Control alt in kontrol.Controls)
        {
            KontroluCevir(alt, anahtarlar);
        }
    }

    /// <summary>
    /// AutoSize açık Krypton kontrolleri, metin çalışma zamanında değişince
    /// kendini yeniden ölçmez; çevrilmiş metin kırpılır. Burada tercih edilen
    /// boyut uygulanır ("Customer Address" -> "Customer Addi" sorununu önler).
    /// </summary>
    private static void BoyutAyarla(Control kontrol)
    {
        if (!kontrol.AutoSize || kontrol.Width == 0 || kontrol.Height == 0)
        {
            return;
        }

        Size onerilen = kontrol.GetPreferredSize(Size.Empty);

        if (onerilen.Width > kontrol.Width)
        {
            kontrol.Width = onerilen.Width;
        }

        if (onerilen.Height > kontrol.Height)
        {
            kontrol.Height = onerilen.Height;
        }
    }

    private static string CevrilmisMetin(Control kontrol, string mevcut, List<string> anahtarlar)
    {
        string kaynak = OrijinalMetin(kontrol, mevcut);

        if (string.IsNullOrWhiteSpace(kaynak) || !AnahtarSayilirMi(kontrol, kaynak))
        {
            return mevcut;
        }

        anahtarlar.Add(kaynak);
        return Cevir(kaynak);
    }

    /// <summary>
    /// Bu metin çeviri anahtarı olarak kaydedilmeli mi?
    /// Sayı, tarih veya simge gibi dinamik değerler anahtar değildir.
    /// </summary>
    private static bool AnahtarSayilirMi(Control kontrol, string metin)
    {
        if (_dinamikKontroller.Contains(kontrol.Name))
        {
            return false;
        }

        // En az iki harf içermeli ("0", "1", "●", "⌂" gibi değerler elenir).
        int harf = 0;

        foreach (char c in metin)
        {
            if (char.IsLetter(c))
            {
                harf++;

                if (harf >= 2)
                {
                    break;
                }
            }
        }

        if (harf < 2)
        {
            return false;
        }

        // Tarih benzeri metinler ("08 Eylül 2026", "01.12.2026 17:13").
        if (DateTime.TryParse(metin, TrKultur, System.Globalization.DateTimeStyles.None, out _))
        {
            return false;
        }

        // Sayı + birim ("193 kayıt", "1.000,00 ₺").
        string sade = metin.Trim();

        if (sade.Length < 3)
        {
            return false;
        }

        return true;
    }

    /// <summary>Kontrolün tasarım metnini döndürür; ilk görüldüğünde saklar.</summary>
    private static string OrijinalMetin(object kontrol, string mevcut)
    {
        if (_orijinalMetinler.TryGetValue(kontrol, out var kaynak))
        {
            return kaynak;
        }

        _orijinalMetinler.Add(kontrol, mevcut);
        return mevcut;
    }
}
