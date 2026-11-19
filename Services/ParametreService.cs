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
    private readonly DbSet<GiderKategori> _giderKategorileri;

    public ParametreService()
    {
        _context = DbContextFactory.Olustur();

        _aracTipleri = _context.AracTipleri;
        _odemeTipleri = _context.OdemeTipleri;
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

    public async Task<List<GelirKategoriDto>> GetAllAracTipi()
    {
        return await _aracTipleri
            .AsNoTracking()
            .OrderBy(k => k.AracTipiId)
            .Select(k => new GelirKategoriDto
            {
                Id = k.AracTipiId,
                GelirKategoriName = k.AracTipiName
            }).ToListAsync();
    }

    public async Task<(bool Basarili, string Mesaj)> AracTipiEkleAsync(string ad)
    {
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

        ad = (ad ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(ad))
            return (false, "Araç tipi boş olamaz.");

        bool varMi = await _aracTipleri
            .AnyAsync(k => k.AracTipiName.ToLower() == ad.ToLower());

        if (varMi)
            return (false, $"'{ad}' tipi zaten kayıtlı.");

        _aracTipleri.Add(new AracTipi { AracTipiName = ad });
        await _context.SaveChangesAsync();

        return (true, "Araç tipi eklendi.");
    }

    public async Task<(bool Basarili, string Mesaj)> AracTipiSilAsync(int id)
    {
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

        var kategori = await _aracTipleri.FirstOrDefaultAsync(k => k.AracTipiId == id);

        if (kategori is null)
            return (false, "Araç tipi bulunamadı.");

        _aracTipleri.Remove(kategori);
        await _context.SaveChangesAsync();

        return (true, "Araç tipi silindi.");
    }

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
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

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
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

        var kategori = await _giderKategorileri.FirstOrDefaultAsync(k => k.GiderKategoriId == id);

        if (kategori is null)
            return (false, "Kategori bulunamadı.");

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
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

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
