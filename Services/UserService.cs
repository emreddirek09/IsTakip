using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using IsTakip.Enum;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Services;

/// <summary>
/// Kullanıcı işlemleri. Her metot kendi <see cref="IsTakipDbContext"/>'ini açar ve
/// kapatır; servis örneği dispose edilmez.
/// </summary>
public class UserService
{
    private const int MinSifreUzunlugu = 4;

    private static IsTakipDbContext Yeni() => DbContextFactory.Olustur();

    public async Task<(bool Basarili, string Mesaj)> KullaniciEkleAsync(
        string kullaniciAdi, string sifre, int roleId)
    {
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

        kullaniciAdi = (kullaniciAdi ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(kullaniciAdi))
            return (false, "Kullanıcı adı boş olamaz.");

        if (string.IsNullOrWhiteSpace(sifre))
            return (false, "Şifre boş olamaz.");

        if (sifre.Length < MinSifreUzunlugu)
            return (false, DilService.Cevir("Şifre en az {0} karakter olmalıdır.", MinSifreUzunlugu));

        if (roleId <= 0)
            return (false, "Lütfen bir rol seçin.");

        using var context = Yeni();

        bool kullaniciVar = await context.Users.AnyAsync(u => u.UserName == kullaniciAdi);
        if (kullaniciVar)
            return (false, DilService.Cevir("'{0}' adlı kullanıcı zaten kayıtlı.", kullaniciAdi));

        bool rolVar = await context.Roles.AnyAsync(r => r.RoleId == roleId);
        if (!rolVar)
            return (false, "Seçilen rol bulunamadı.");

        var yeniKullanici = new User
        {
            UserName = kullaniciAdi,
            IsActive = true,
            CreatedDate = DateTime.Now
        };

        var hasher = new PasswordHasher<User>();
        yeniKullanici.PasswordHash = hasher.HashPassword(yeniKullanici, sifre);

        yeniKullanici.UserRoles.Add(new UserRole { RoleId = roleId });

        context.Users.Add(yeniKullanici);
        await context.SaveChangesAsync();

        return (true, "Kullanıcı eklendi.");
    }

    public async Task<List<UserListeDto>> GetKullaniciListesiAsync()
    {
        using var context = Yeni();

        return await context.Users
            .AsNoTracking()
            .Where(u => u.UserName != RoleEnum.Admin.ToString() && u.UserName != RoleEnum.Administrator.ToString())
            .OrderBy(u => u.UserName)
            .Select(u => new UserListeDto
            {
                Id = u.UserId,
                UserName = u.UserName,
                RoleName = u.UserRoles
                    .Select(ur => ur.Role.RoleName)
                    .FirstOrDefault() ?? "-",
                IsActive = u.IsActive,
                CreatedDate = u.CreatedDate
            })
            .ToListAsync();
    }

    public async Task<(bool Basarili, string Mesaj)> KullaniciSilAsync(int userId)
    {
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

        using var context = Yeni();

        User? kullanici = await context.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (kullanici is null)
            return (false, "Kullanıcı bulunamadı.");

        context.Users.Remove(kullanici);
        await context.SaveChangesAsync();

        return (true, "Kullanıcı silindi.");
    }

    public async Task<(bool Basarili, string Mesaj)> KullaniciDurumDegistirAsync(int userId)
    {
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

        using var context = Yeni();

        User? kullanici = await context.Users.FirstOrDefaultAsync(u => u.UserId == userId);

        if (kullanici is null)
            return (false, "Kullanıcı bulunamadı.");

        kullanici.IsActive = !kullanici.IsActive;
        await context.SaveChangesAsync();

        return (true, kullanici.IsActive
            ? "Kullanıcı aktifleştirildi."
            : "Kullanıcı pasifleştirildi.");
    }

    public async Task<(User User, bool Basarili)> KullaniciGirisKontrolAsync(string kullaniciAdi, string sifre)
    {
        using var context = Yeni();

        User? kullanici = await context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.UserName == kullaniciAdi && u.IsActive);

        if (kullanici is null)
            return (null, false);

        var hasher = new PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(kullanici, kullanici.PasswordHash, sifre);

        return (kullanici, result == PasswordVerificationResult.Success);
    }
}
