using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Services;

/// <summary>
/// Tanım tabloları (gelir türü, ödeme tipi, gider kategorisi, rol) üzerinde işlemler.
/// Her metot kendi <see cref="IsTakipDbContext"/>'ini açar ve kapatır.
/// </summary>
public class ParametreService
{
    private static IsTakipDbContext Yeni() => DbContextFactory.Olustur();

    public async Task<List<GelirTuruDto>> GetAllGelirTurleri()
    {
        using var context = Yeni();

        return await context.GelirTurleri
            .AsNoTracking()
            .Select(at => new GelirTuruDto
            {
                Id = at.GelirTuruId,
                GelirTuruName = at.GelirTuruName
            })
            .ToListAsync();
    }

    public async Task<List<OdemeTipiDto>> GetAllOdemeTipleri()
    {
        using var context = Yeni();

        var liste = await context.OdemeTipleri
            .AsNoTracking()
            .Select(ot => new OdemeTipiDto
            {
                Id = ot.OdemeTipiId,
                OdemeTipiName = ot.OdemeTipiName
            })
            .ToListAsync();

        // "Seçiniz" gibi yer tutucu metinler veritabanında Türkçe tutulur;
        // yalnızca gösterim sırasında aktif dile çevrilir (kayıt değişmez).
        foreach (var dto in liste)
        {
            dto.OdemeTipiName = DilService.Cevir(dto.OdemeTipiName);
        }

        return liste;
    }

    public async Task<List<RoleDto>> GetAllRoles()
    {
        using var context = Yeni();

        return await context.Roles
            .AsNoTracking()
            .OrderBy(r => r.RoleName)
            .Select(r => new RoleDto
            {
                Id = r.RoleId,
                RoleName = r.RoleName
            })
            .ToListAsync();
    }

    public async Task<List<GelirKategoriDto>> GetAllGelirTuru()
    {
        using var context = Yeni();

        return await context.GelirTurleri
            .AsNoTracking()
            .OrderBy(k => k.GelirTuruId)
            .Select(k => new GelirKategoriDto
            {
                Id = k.GelirTuruId,
                GelirKategoriName = k.GelirTuruName
            })
            .ToListAsync();
    }

    public async Task<(bool Basarili, string Mesaj)> GelirTuruEkleAsync(string ad)
    {
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

        ad = (ad ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(ad))
            return (false, "Gelir türü boş olamaz.");

        using var context = Yeni();

        bool varMi = await context.GelirTurleri
            .AnyAsync(k => k.GelirTuruName.ToLower() == ad.ToLower());

        if (varMi)
            return (false, DilService.Cevir("'{0}' türü zaten kayıtlı.", ad));

        context.GelirTurleri.Add(new GelirTuru { GelirTuruName = ad });
        await context.SaveChangesAsync();

        return (true, "Gelir türü eklendi.");
    }

    public async Task<(bool Basarili, string Mesaj)> GelirTuruSilAsync(int id)
    {
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

        using var context = Yeni();

        GelirTuru? kategori = await context.GelirTurleri.FirstOrDefaultAsync(k => k.GelirTuruId == id);

        if (kategori is null)
            return (false, "Gelir türü bulunamadı.");

        // Kullanımdaysa silme yerine engelle: aksi hâlde mevcut gelir kayıtları
        // "Gelir türü bulunamadı" durumuna düşer.
        bool kullaniliyor = await context.Gelirler.AnyAsync(g => g.GelirTuruId == id);

        if (kullaniliyor)
            return (false, "Bu gelir türü gelir kayıtlarında kullanıldığı için silinemez.");

        context.GelirTurleri.Remove(kategori);
        await context.SaveChangesAsync();

        return (true, "Gelir türü silindi.");
    }

    public async Task<List<GiderKategoriDto>> GetGiderKategorileriAsync()
    {
        using var context = Yeni();

        return await context.GiderKategorileri
            .AsNoTracking()
            .OrderBy(k => k.GiderTuru)
            .Select(k => new GiderKategoriDto
            {
                Id = k.GiderKategoriId,
                GiderKategoriName = k.GiderTuru,
                IsActive = k.IsActive
            })
            .ToListAsync();
    }

    public async Task<(bool Basarili, string Mesaj)> GiderKategoriEkleAsync(string ad)
    {
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

        ad = (ad ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(ad))
            return (false, "Kategori adı boş olamaz.");

        using var context = Yeni();

        bool varMi = await context.GiderKategorileri
            .AnyAsync(k => k.GiderTuru.ToLower() == ad.ToLower());

        if (varMi)
            return (false, DilService.Cevir("'{0}' kategorisi zaten kayıtlı.", ad));

        context.GiderKategorileri.Add(new GiderKategori { GiderTuru = ad, IsActive = true });
        await context.SaveChangesAsync();

        return (true, "Gider kategorisi eklendi.");
    }

    public async Task<(bool Basarili, string Mesaj)> GiderKategoriSilAsync(int id)
    {
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

        using var context = Yeni();

        GiderKategori? kategori = await context.GiderKategorileri.FirstOrDefaultAsync(k => k.GiderKategoriId == id);

        if (kategori is null)
            return (false, "Kategori bulunamadı.");

        bool kullaniliyor = await context.Giderler.AnyAsync(g => g.GiderKategoriId == id);

        if (kullaniliyor)
            return (false, "Bu kategori gider kayıtlarında kullanıldığı için silinemez. Bunun yerine pasifleştirin.");

        context.GiderKategorileri.Remove(kategori);
        await context.SaveChangesAsync();

        return (true, "Gider kategorisi silindi.");
    }

    public async Task<(bool Basarili, string Mesaj)> GiderKategoriDurumDegistirAsync(int id)
    {
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

        using var context = Yeni();

        GiderKategori? kategori = await context.GiderKategorileri.FirstOrDefaultAsync(k => k.GiderKategoriId == id);

        if (kategori is null)
            return (false, "Kategori bulunamadı.");

        kategori.IsActive = !kategori.IsActive;
        await context.SaveChangesAsync();

        return (true, kategori.IsActive
            ? "Kategori aktifleştirildi."
            : "Kategori pasifleştirildi.");
    }
}
