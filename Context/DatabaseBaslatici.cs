using System.Data;
using System.Data.Common;
using IsTakip.Entities;
using IsTakip.Enum;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IsTakip.Context;

public static class DatabaseBaslatici
{
    private static readonly (string Ad, string Aciklama)[] VarsayilanRoller =
    {
        ($"{RoleEnum.Admin}", "Tüm ayarlara erişimi olan yönetici" ),
        ($"{RoleEnum.Staff}", "Günlük satış ve kayıt işlemleri"),
        ($"{RoleEnum.Employe}", "Sadece kayıt işlemleri")
    };

    private static readonly (int Id, string Ad)[] VarsayilanOdemeTipleri =
    {
        (OdemeTipiSabiti.Seciniz, "Seçiniz"),
        (OdemeTipiSabiti.Nakit, "Nakit"),
        (OdemeTipiSabiti.KrediKarti, "Kredi Kartı")
    };

    private const string VarsayilanYoneticiAdi = "Admin";

    private const string VarsayilanAdministratorAdi = "Administrator";

    private const string VarsayilanYoneticiRolu = "Admin";

    // İlk şifreler yalnızca .env dosyasından (veya ortam değişkeninden) okunur.
    // Rastgele üretim YOKTUR: lisanslama elle yapıldığı için yönetici şifreyi
    // kendisi tanımlar ve iki tarafta aynı değer kullanılır.
    private const string YoneticiSifreAnahtari = "Bootstrap:AdminPassword";
    private const string AdministratorSifreAnahtari = "Bootstrap:AdministratorPassword";
    private const string YoneticiSifreOrtami = "ISTAKIP_ADMIN_PASSWORD";
    private const string AdministratorSifreOrtami = "ISTAKIP_ADMINISTRATOR_PASSWORD";

    private const int EnKisaSifre = 4;

    public static void Hazirla()
    {
        DbConfiguration.Baslat();

        Directory.CreateDirectory(VeritabaniAyarlari.Klasor);

        using IsTakipDbContext context = DbContextFactory.Olustur();
        try
        {
            if (context.Database.GetMigrations().Any())
            {
                if (context.Database.GetPendingMigrations().Any())
                {
                    context.Database.Migrate();
                }
            }
            else
            {
                context.Database.EnsureCreated();
            } 
        }
        catch (Exception)
        {

            throw;
        }
        finally
        {

            RolleriOlustur(context);
            OdemeTipleriniOlustur(context);
            YoneticiOlustur(context);
        }
    }
       

    private static void YoneticiOlustur(IsTakipDbContext context)
    {
        if (context.Users.Any())
        {
            // Veritabanı zaten kurulu: hesapları .env ile hizala. Böylece
            // .env'de tanımlanan şifre her zaman geçerli olur.
            BootstrapSifreleriniHizala(context);
            return;
        }

        Role? rol = context.Roles.FirstOrDefault(r => r.RoleName == VarsayilanYoneticiRolu);

        if (rol is null)
        {
            throw new InvalidOperationException(
                $"'{VarsayilanYoneticiRolu}' rolü bulunamadı; yönetici hesabı oluşturulamadı.");
        }

        // Şifre kaynağı: .env → ortam değişkeni. Eksikse kurulum durdurulur;
        // rastgele şifre üretilmez.
        string yoneticiSifre =
            SifreBelirle(YoneticiSifreAnahtari, YoneticiSifreOrtami, VarsayilanYoneticiAdi);

        string administratorSifre =
            SifreBelirle(AdministratorSifreAnahtari, AdministratorSifreOrtami, VarsayilanAdministratorAdi);

        User yonetici = new()
        {
            UserName = VarsayilanYoneticiAdi,
            IsActive = true,
            CreatedDate = DateTime.Now
        };

        User administrator = new()
        {
            UserName = VarsayilanAdministratorAdi,
            IsActive = true,
            CreatedDate = DateTime.Now
        };

        PasswordHasher<User> hasher = new();
        yonetici.PasswordHash = hasher.HashPassword(yonetici, yoneticiSifre);
        administrator.PasswordHash = hasher.HashPassword(administrator, administratorSifre);

        context.Users.AddRange(yonetici, administrator);
        context.SaveChanges();

        context.UserRoles.AddRange(
            new UserRole { UserId = yonetici.UserId, RoleId = rol.RoleId },
            new UserRole { UserId = administrator.UserId, RoleId = rol.RoleId });

        context.SaveChanges();

        Log.Information(
            "İlk yönetici hesapları .env dosyasındaki şifrelerle oluşturuldu: {Yonetici}, {Administrator}",
            VarsayilanYoneticiAdi, VarsayilanAdministratorAdi);
    }

    /// <summary>
    /// Mevcut veritabanındaki Admin / Administrator hesaplarının şifresini
    /// <c>.env</c> değerleriyle eşitler. Şifre zaten aynıysa hiçbir şey yapmaz.
    /// .env'de değer yoksa o hesap atlanır (kurulum bozulmaz).
    /// </summary>
    private static void BootstrapSifreleriniHizala(IsTakipDbContext context)
    {
        PasswordHasher<User> hasher = new();

        Hizala(VarsayilanYoneticiAdi, YoneticiSifreOrtami, YoneticiSifreAnahtari);
        Hizala(VarsayilanAdministratorAdi, AdministratorSifreOrtami, AdministratorSifreAnahtari);

        context.SaveChanges();

        void Hizala(string kullaniciAdi, string ortamAdi, string ayarAnahtari)
        {
            string? sifre = SifreOku(ortamAdi, ayarAnahtari);

            if (sifre is null)
            {
                return;
            }

            User? kullanici = context.Users.FirstOrDefault(u => u.UserName == kullaniciAdi);

            if (kullanici is null)
            {
                return;
            }

            PasswordVerificationResult sonuc =
                hasher.VerifyHashedPassword(kullanici, kullanici.PasswordHash, sifre);

            if (sonuc == PasswordVerificationResult.Success)
            {
                // Her açılışta tek satır: şifrenin hangi kaynaktan geldiğini
                // görmeyi kolaylaştırır (şifre değeri asla yazılmaz).
                Log.Information("{Kullanici} şifresi .env değeriyle eşleşiyor.", kullaniciAdi);
                return;
            }

            kullanici.PasswordHash = hasher.HashPassword(kullanici, sifre);

            Log.Warning(
                "{Kullanici} hesabının şifresi .env değeriyle güncellendi. " +
                "Eski şifre artık geçersiz.",
                kullaniciAdi);
        }
    }

    /// <summary>
    /// .env / ortam değişkeninden şifreyi okur. Tanımlı değilse <c>null</c> döner
    /// (hata vermez). Zorunlu durumlar için <see cref="SifreBelirle"/> kullanılır.
    /// </summary>
    private static string? SifreOku(string ortamAdi, string ayarAnahtari)
    {
        // .env anahtarları yapılandırmaya olduğu gibi eklenir (örn. ISTAKIP_ADMIN_PASSWORD).
        string? ayarlanan = DbConfiguration.GetDeger(ortamAdi)
            ?? DbConfiguration.GetDeger(ayarAnahtari)
            ?? Environment.GetEnvironmentVariable(ortamAdi);

        return string.IsNullOrWhiteSpace(ayarlanan) ? null : ayarlanan.Trim();
    }

    /// <summary>
    /// İlk yönetici şifresini <c>.env</c> dosyasından (veya ortam değişkeninden)
    /// okur. Değer yoksa kurulum anlaşılır bir hatayla durur — rastgele şifre
    /// üretilmez, çünkü lisanslama elle yapılıyor ve iki taraf aynı şifreyi bilmeli.
    /// </summary>
    private static string SifreBelirle(string ayarAnahtari, string ortamAdi, string kullaniciAdi)
    {
        string? sifre = SifreOku(ortamAdi, ayarAnahtari);

        if (sifre is null)
        {
            throw new InvalidOperationException(
                $"'{kullaniciAdi}' hesabının şifresi tanımlı değil." + Environment.NewLine +
                $"Proje kökündeki .env dosyasına şu satırı ekleyin:" + Environment.NewLine +
                $"    {ortamAdi}=<şifre>" + Environment.NewLine +
                $"(Alternatif: ortam değişkeni {ortamAdi} veya '{ayarAnahtari}' ayarı.)");
        }

        if (sifre.Length < EnKisaSifre)
        {
            throw new InvalidOperationException(
                $"'{kullaniciAdi}' şifresi .env içinde en az {EnKisaSifre} karakter olmalıdır.");
        }

        Log.Information("{Kullanici} hesabının ilk şifresi .env / ortam değişkeninden okundu.",
            kullaniciAdi);

        return sifre;
    }

    private static void OdemeTipleriniOlustur(IsTakipDbContext context)
    {
        if (context.OdemeTipleri.Any())
        {
            return;
        }

        foreach ((int id, string ad) in VarsayilanOdemeTipleri)
        {
            context.OdemeTipleri.Add(new OdemeTipi
            {
                OdemeTipiName = ad
            });
        }

        context.SaveChanges();
    }

    private static void RolleriOlustur(IsTakipDbContext context)
    {
        bool eklendi = false;

        foreach ((string ad, string aciklama) in VarsayilanRoller)
        {
            bool varMi = context.Roles.Any(r => r.RoleName == ad);

            if (varMi)
            {
                continue;
            }

            context.Roles.Add(new Role
            {
                RoleName = ad,
                Description = aciklama
            });

            eklendi = true;
        }

        if (eklendi)
        {
            context.SaveChanges();
        }
    }
}
