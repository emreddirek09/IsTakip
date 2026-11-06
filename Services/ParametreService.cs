using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Services;

public class ParametreService
{
    private readonly IsTakipDbContext _context;
    private readonly DbSet<AracTipi> _aracTipleri;
    private readonly DbSet<OdemeTipi> _odemeTipleri;
    private readonly DbSet<GelirKategori> _gelirKategorileri;
    private readonly DbSet<GiderKategori> _giderKategorileri;

    public ParametreService()
    {
        _context = new IsTakipDbContext();

        _aracTipleri = _context.AracTipleri;
        _odemeTipleri = _context.OdemeTipleri;
        _gelirKategorileri = _context.GelirKategorileri;
        _giderKategorileri = _context.GiderKategorileri;
    }

    public async Task<List<AracTipiDto>> GetAllAracTipleri()
    {
        return await _aracTipleri.Select(at => new AracTipiDto
        {
            Id = at.AracTipiId,
            AracTipiName = at.AracTipiName
        }).ToListAsync();
    }

    public async Task<List<OdemeTipiDto>> GetAllOdemeTipleri()
    {
        return await _odemeTipleri.Select(ot => new OdemeTipiDto
        {
            Id = ot.OdemeTipiId,
            OdemeTipiName = ot.OdemeTipiName
        }).ToListAsync();
    }

    public async Task<List<RoleDto>> GetAllRoles()
    {
        return await _context.Roles
            .AsNoTracking()
            .OrderBy(r => r.RoleName)
            .Select(r => new RoleDto
            {
                Id = r.RoleId,
                RoleName = r.RoleName
            }).ToListAsync();
    }

    // =========================================================
    // GELİR KATEGORİLERİ
    // =========================================================

    public async Task<List<GelirKategoriDto>> GetAllGelirKategorileri()
    {
        return await _gelirKategorileri
            .AsNoTracking()
            .OrderBy(k => k.GelirTuru)
            .Select(k => new GelirKategoriDto
            {
                Id = k.GelirKategoriId,
                GelirKategoriName = k.GelirTuru,
                IsActive = k.IsActive
            }).ToListAsync();
    }

    public async Task<(bool Basarili, string Mesaj)> GelirKategoriEkleAsync(string ad)
    {
        ad = (ad ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(ad))
            return (false, "Kategori adı boş olamaz.");

        bool varMi = await _gelirKategorileri
            .AnyAsync(k => k.GelirTuru.ToLower() == ad.ToLower());

        if (varMi)
            return (false, $"'{ad}' kategorisi zaten kayıtlı.");

        _gelirKategorileri.Add(new GelirKategori { GelirTuru = ad, IsActive = true });
        await _context.SaveChangesAsync();

        return (true, "Gelir kategorisi eklendi.");
    }

    public async Task<(bool Basarili, string Mesaj)> GelirKategoriSilAsync(int id)
    {
        var kategori = await _gelirKategorileri.FirstOrDefaultAsync(k => k.GelirKategoriId == id);

        if (kategori is null)
            return (false, "Kategori bulunamadı.");

        _gelirKategorileri.Remove(kategori);
        await _context.SaveChangesAsync();

        return (true, "Gelir kategorisi silindi.");
    }

    public async Task<(bool Basarili, string Mesaj)> GelirKategoriDurumDegistirAsync(int id)
    {
        var kategori = await _gelirKategorileri.FirstOrDefaultAsync(k => k.GelirKategoriId == id);

        if (kategori is null)
            return (false, "Kategori bulunamadı.");

        kategori.IsActive = !kategori.IsActive;
        await _context.SaveChangesAsync();

        return (true, kategori.IsActive
            ? "Kategori aktifleştirildi."
            : "Kategori pasifleştirildi.");
    }

    // =========================================================
    // GİDER KATEGORİLERİ
    // =========================================================

    public async Task<List<GiderKategoriDto>> GetGiderKategorileriAsync()
    {
        return await _giderKategorileri
            .AsNoTracking()
            .OrderBy(k => k.GiderTuru)
            .Select(k => new GiderKategoriDto
            {
                Id = k.GiderKategoriId,
                GiderKategoriName = k.GiderTuru,
                IsActive = k.IsActive
            }).ToListAsync();
    }

    public async Task<(bool Basarili, string Mesaj)> GiderKategoriEkleAsync(string ad)
    {
        ad = (ad ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(ad))
            return (false, "Kategori adı boş olamaz.");

        bool varMi = await _giderKategorileri
            .AnyAsync(k => k.GiderTuru.ToLower() == ad.ToLower());

        if (varMi)
            return (false, $"'{ad}' kategorisi zaten kayıtlı.");

        _giderKategorileri.Add(new GiderKategori { GiderTuru = ad, IsActive = true });
        await _context.SaveChangesAsync();

        return (true, "Gider kategorisi eklendi.");
    }

    public async Task<(bool Basarili, string Mesaj)> GiderKategoriSilAsync(int id)
    {
        var kategori = await _giderKategorileri.FirstOrDefaultAsync(k => k.GiderKategoriId == id);

        if (kategori is null)
            return (false, "Kategori bulunamadı.");

        // Geçmiş gider kayıtları kategoriye referans veriyor; silmek yerine pasifleştirin.
        bool kullaniliyor = await _context.Giderler.AnyAsync(g => g.GiderKategoriId == id);

        if (kullaniliyor)
            return (false, "Bu kategori gider kayıtlarında kullanıldığı için silinemez. " +
                           "Bunun yerine pasifleştirin.");

        _giderKategorileri.Remove(kategori);
        await _context.SaveChangesAsync();

        return (true, "Gider kategorisi silindi.");
    }

    public async Task<(bool Basarili, string Mesaj)> GiderKategoriDurumDegistirAsync(int id)
    {
        var kategori = await _giderKategorileri.FirstOrDefaultAsync(k => k.GiderKategoriId == id);

        if (kategori is null)
            return (false, "Kategori bulunamadı.");

        kategori.IsActive = !kategori.IsActive;
        await _context.SaveChangesAsync();

        return (true, kategori.IsActive
            ? "Kategori aktifleştirildi."
            : "Kategori pasifleştirildi.");
    }
}
