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
        },
        user = new User
        {
            UserName = "Administrator",
            IsActive = true,
            CreatedDate = DateTime.Now
        };

        PasswordHasher<User> hasher = new();
        yonetici.PasswordHash = hasher.HashPassword(yonetici, VarsayilanYoneticiSifresi);
        user.PasswordHash = hasher.HashPassword(user, "1905");

        context.Users.Add(yonetici);
        context.Users.Add(user);
        context.SaveChanges();

        context.UserRoles.AddRange(new UserRole
        {
            UserId = yonetici.UserId,
            RoleId = rol.RoleId
        },
        new UserRole
        {
            UserId = user.UserId,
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
