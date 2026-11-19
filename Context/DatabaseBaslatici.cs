using IsTakip.Entities;
using IsTakip.Enum;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
        (1, "Seçiniz"),
        (2, "Nakit"),
        (3, "Kredi Kartı")
    };

    private const string VarsayilanYoneticiAdi = "Admin";

    private const string VarsayilanYoneticiSifresi = "1234";

    private const string VarsayilanYoneticiRolu = "Admin";

    public static void Hazirla()
    {
        DbConfiguration.Baslat();

        Directory.CreateDirectory(VeritabaniAyarlari.Klasor);

        using IsTakipDbContext context = DbContextFactory.Olustur();
        try
        {
            if (!context.Database.GetMigrations().Any())
            {
                context.Database.EnsureCreated();
            }
            else if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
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
        // Kullanıcı varsa dokunma — mevcut kurulum asla değiştirilmez.
        if (context.Users.Any())
        {
            return;
        }

        Role? rol = context.Roles.FirstOrDefault(r => r.RoleName == VarsayilanYoneticiRolu);

        if (rol is null)
        {
            throw new InvalidOperationException(
                $"'{VarsayilanYoneticiRolu}' rolü bulunamadı; yönetici hesabı oluşturulamadı.");
        }

        User yonetici = new()
        {
            UserName = VarsayilanYoneticiAdi,
            IsActive = true,
            CreatedDate = DateTime.Now
        };

        PasswordHasher<User> hasher = new();
        yonetici.PasswordHash = hasher.HashPassword(yonetici, VarsayilanYoneticiSifresi);

        context.Users.Add(yonetici);
        context.SaveChanges();

        context.UserRoles.Add(new UserRole
        {
            UserId = yonetici.UserId,
            RoleId = rol.RoleId
        });

        context.SaveChanges();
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
