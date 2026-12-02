using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Services;

public class ParametreService
{
    private readonly IsTakipDbContext _context;
    private readonly DbSet<GelirTuru> _gelirTurleri;
    private readonly DbSet<OdemeTipi> _odemeTipleri;
    private readonly DbSet<GiderKategori> _giderKategorileri;

    public ParametreService()
    {
        _context = DbContextFactory.Olustur();

        _gelirTurleri = _context.GelirTurleri;
        _odemeTipleri = _context.OdemeTipleri;
        _giderKategorileri = _context.GiderKategorileri;
    }

    public async Task<List<GelirTuruDto>> GetAllGelirTurleri()
    {
        return await _gelirTurleri.Select(at => new GelirTuruDto
        {
            Id = at.GelirTuruId,
            GelirTuruName = at.GelirTuruName
        }).ToListAsync();
    }

    public async Task<List<OdemeTipiDto>> GetAllOdemeTipleri()
    {
        var liste = await _odemeTipleri.Select(ot => new OdemeTipiDto
        {
            Id = ot.OdemeTipiId,
            OdemeTipiName = ot.OdemeTipiName
        }).ToListAsync();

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
        return await _context.Roles
            .AsNoTracking()
            .OrderBy(r => r.RoleName)
            .Select(r => new RoleDto
            {
                Id = r.RoleId,
                RoleName = r.RoleName
            }).ToListAsync();
    }

    public async Task<List<GelirKategoriDto>> GetAllGelirTuru()
    {
        return await _gelirTurleri
            .AsNoTracking()
            .OrderBy(k => k.GelirTuruId)
            .Select(k => new GelirKategoriDto
            {
                Id = k.GelirTuruId,
                GelirKategoriName = k.GelirTuruName
            }).ToListAsync();
    }

    public async Task<(bool Basarili, string Mesaj)> GelirTuruEkleAsync(string ad)
    {
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

        ad = (ad ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(ad))
            return (false, "Gelir türü boş olamaz.");

        bool varMi = await _gelirTurleri
            .AnyAsync(k => k.GelirTuruName.ToLower() == ad.ToLower());

        if (varMi)
            return (false, DilService.Cevir("'{0}' türü zaten kayıtlı.", ad));

        _gelirTurleri.Add(new GelirTuru { GelirTuruName = ad });
        await _context.SaveChangesAsync();

        return (true, "Gelir türü eklendi.");
    }

    public async Task<(bool Basarili, string Mesaj)> GelirTuruSilAsync(int id)
    {
        if (LisansKontrol.LisansStatus == false)
            return (false, "Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz.");

        var kategori = await _gelirTurleri.FirstOrDefaultAsync(k => k.GelirTuruId == id);

        if (kategori is null)
            return (false, "Gelir türü bulunamadı.");

        _gelirTurleri.Remove(kategori);
        await _context.SaveChangesAsync();

        return (true, "Gelir türü silindi.");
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
            return (false, DilService.Cevir("'{0}' kategorisi zaten kayıtlı.", ad));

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
            return (false, "Bu kategori gider kayıtlarında kullanıldığı için silinemez. Bunun yerine pasifleştirin.");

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
