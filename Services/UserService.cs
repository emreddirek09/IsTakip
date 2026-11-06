using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Services;

public class UserService
{
    private const int MinSifreUzunlugu = 4;

    private readonly IsTakipDbContext _context;
    private readonly DbSet<User> _users;

    public UserService()
    {
        _context = new IsTakipDbContext();
        _users = _context.Users;
    }

    /// <summary>Yeni kullanıcı ekler; şifre düz metin olarak saklanmaz, hash'lenir.</summary>
    public async Task<(bool Basarili, string Mesaj)> KullaniciEkleAsync(
        string kullaniciAdi, string sifre, int roleId)
    {
        kullaniciAdi = (kullaniciAdi ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(kullaniciAdi))
            return (false, "Kullanıcı adı boş olamaz.");

        if (string.IsNullOrWhiteSpace(sifre))
            return (false, "Şifre boş olamaz.");

        if (sifre.Length < MinSifreUzunlugu)
            return (false, $"Şifre en az {MinSifreUzunlugu} karakter olmalıdır.");

        if (roleId <= 0)
            return (false, "Lütfen bir rol seçin.");

        bool kullaniciVar = await _users.AnyAsync(u => u.UserName == kullaniciAdi);
        if (kullaniciVar)
            return (false, $"'{kullaniciAdi}' adlı kullanıcı zaten kayıtlı.");

        bool rolVar = await _context.Roles.AnyAsync(r => r.RoleId == roleId);
        if (!rolVar)
            return (false, "Seçilen rol bulunamadı.");

        var yeniKullanici = new User
        {
            UserName = kullaniciAdi,
            IsActive = true,
            CreatedDate = DateTime.Now
        };

        // PasswordHasher yalnızca tuz + hash üretir; düz metin saklanmaz.
        var hasher = new PasswordHasher<User>();
        yeniKullanici.PasswordHash = hasher.HashPassword(yeniKullanici, sifre);

        yeniKullanici.UserRoles.Add(new UserRole { RoleId = roleId });

        _users.Add(yeniKullanici);
        await _context.SaveChangesAsync();

        return (true, "Kullanıcı eklendi.");
    }

    public async Task<List<UserListeDto>> GetKullaniciListesiAsync()
    {
        return await _users
            .AsNoTracking()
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
        var kullanici = await _users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (kullanici is null)
            return (false, "Kullanıcı bulunamadı.");

        _users.Remove(kullanici);
        await _context.SaveChangesAsync();

        return (true, "Kullanıcı silindi.");
    }

    /// <summary>Aktif/pasif durumunu tersine çevirir.</summary>
    public async Task<(bool Basarili, string Mesaj)> KullaniciDurumDegistirAsync(int userId)
    {
        var kullanici = await _users.FirstOrDefaultAsync(u => u.UserId == userId);

        if (kullanici is null)
            return (false, "Kullanıcı bulunamadı.");

        kullanici.IsActive = !kullanici.IsActive;
        await _context.SaveChangesAsync();

        return (true, kullanici.IsActive
            ? "Kullanıcı aktifleştirildi."
            : "Kullanıcı pasifleştirildi.");
    }


    public async Task<bool> KullaniciGirisKontrolAsync(string kullaniciAdi, string sifre)
    {
        var kullanici = await _users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.UserName == kullaniciAdi && u.IsActive);
        if (kullanici is null)
            return false;
        var hasher = new PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(kullanici, kullanici.PasswordHash, sifre);
        return result == PasswordVerificationResult.Success;
    }
}
