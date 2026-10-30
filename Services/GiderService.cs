
using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Repositories;

public class GiderService
{

    private readonly IsTakipDbContext _context;
    private readonly DbSet<GiderKategori> _giderKategoriler;
    private readonly DbSet<Gider> _giderler;
    public GiderService()
    {
        _context = new IsTakipDbContext();
        _giderKategoriler = _context.GiderKategorileri;
        _giderler = _context.Giderler;

    }
    public async Task<List<GiderKategoriDto>> GetAllGiderKategorileri()
    {

        return await _giderKategoriler.Select(gk => new GiderKategoriDto
        {
            Id = gk.GiderKategoriId,
            GiderKategoriName = gk.GiderTuru
        }).ToListAsync();
    }

    public async Task<(List<GiderDto> Kayitlar, int ToplamKayitSayisi)> GetAllWithDetails(int sayfaNumarasi, int sayfaBasinaKayit)
    {
        var skipMiktari = (sayfaNumarasi - 1) * sayfaBasinaKayit;

        int toplamKayitSayisi = await _giderler.CountAsync();

        var kayitlar = await _giderler
            .AsNoTracking()

            // Gider Kategorisi: LEFT JOIN
            .GroupJoin(
                _context.GiderKategorileri.AsNoTracking(),
                gider => gider.GiderKategoriId,
                kategori => kategori.GiderKategoriId,
                (gider, kategoriler) => new
                {
                    Gider = gider,
                    Kategoriler = kategoriler
                })
            .SelectMany(
                x => x.Kategoriler.DefaultIfEmpty(),
                (x, kategori) => new
                {
                    x.Gider,
                    Kategori = kategori
                })

            // Ödeme Tipi: LEFT JOIN
            .GroupJoin(
                _context.OdemeTipleri.AsNoTracking(),
                x => x.Gider.OdemeTipiId,
                odeme => odeme.OdemeTipiId,
                (x, odemeler) => new
                {
                    x.Gider,
                    x.Kategori,
                    Odemeler = odemeler
                })
            .SelectMany(
                x => x.Odemeler.DefaultIfEmpty(),
                (x, odeme) => new GiderDto
                {
                    Id = x.Gider.GiderId,
                    OlusturmaTarihi = x.Gider.Tarih,

                    GiderKategoriName = x.Kategori != null
                        ? x.Kategori.GiderTuru
                        : "Kategori bulunamadı",

                    Aciklama = x.Gider.GiderAciklama,

                    OdemeYöntemiName = odeme != null
                        ? odeme.OdemeTipiName
                        : "Ödeme tipi bulunamadı",

                    Tutar = x.Gider.Miktar
                })
            .OrderByDescending(x => x.OlusturmaTarihi)
            .Skip(skipMiktari)
            .Take(sayfaBasinaKayit)
            .ToListAsync();

        return (kayitlar, toplamKayitSayisi);
    }


    public async Task<(List<GiderDto> Kayitlar, int ToplamKayitSayisi)> GetAllWithDetails2(GiderDto filtreDto)
    {
        // Sayfalama için skip miktarını hesaplayalım
        var skipMiktari = (filtreDto.sayfaNumarasi - 1) * filtreDto.sayfaBasinaKayit;

        // 1. Temel Join ve DTO Dönüşüm Sorgusu (IQueryable)
        var query = _giderler
            .AsNoTracking()

            // Gider Kategorisi: LEFT JOIN
            .GroupJoin(
                _context.GiderKategorileri.AsNoTracking(),
                gider => gider.GiderKategoriId,
                kategori => kategori.GiderKategoriId,
                (gider, kategoriler) => new { Gider = gider, Kategoriler = kategoriler })
            .SelectMany(
                x => x.Kategoriler.DefaultIfEmpty(),
                (x, kategori) => new { x.Gider, Kategori = kategori })

            // Ödeme Tipi: LEFT JOIN
            .GroupJoin(
                _context.OdemeTipleri.AsNoTracking(),
                x => x.Gider.OdemeTipiId,
                odeme => odeme.OdemeTipiId,
                (x, odemeler) => new { x.Gider, x.Kategori, Odemeler = odemeler })
            .SelectMany(
                x => x.Odemeler.DefaultIfEmpty(),
                (x, odeme) => new GiderDto
                {
                    Id = x.Gider.GiderId,
                    OlusturmaTarihi = x.Gider.Tarih,

                    // DTO'nuzda bu alanlar zaten var, doğrudan atıyoruz:
                    GiderKategoriId = x.Gider.GiderKategoriId,
                    OdemeYöntemiId = x.Gider.OdemeTipiId,
                    GiderKategoriName = x.Kategori != null ? x.Kategori.GiderTuru : "Kategori bulunamadı",
                    Aciklama = x.Gider.GiderAciklama,
                    OdemeYöntemiName = odeme != null ? odeme.OdemeTipiName : "Ödeme tipi bulunamadı",
                    Tutar = x.Gider.Miktar
                });

        // 2. Dinamik Filtreleri Ekle

        // Gider Türü (Kategori) Filtresi
        if (!string.IsNullOrEmpty(filtreDto.GiderKategoriId.ToString()) && filtreDto.GiderKategoriId != 1)
        {
            query = query.Where(x => x.GiderKategoriId == filtreDto.GiderKategoriId);
        }
 

        if (filtreDto.OdemeYöntemiId.HasValue && filtreDto.OdemeYöntemiId != 1)
        {
            query = query.Where(x => x.OdemeYöntemiId == filtreDto.OdemeYöntemiId.Value);
        }

        // Gider Açıklaması Filtresi (Metin içinde geçen - Contains)
        if (!string.IsNullOrEmpty(filtreDto.Aciklama))
        {
            query = query.Where(x => x.Aciklama != null && x.Aciklama.Contains(filtreDto.Aciklama));
        }

        // 3. Toplam Kayıt Sayısını Al
        int toplamKayitSayisi = await query.CountAsync();

        // 4. Sıralama, Sayfalama ve Listeyi Çekme
        var kayitlar = await query
            .OrderByDescending(x => x.OlusturmaTarihi)
            .Skip(skipMiktari)
            .Take(filtreDto.sayfaBasinaKayit)
            .ToListAsync();

        return (kayitlar, toplamKayitSayisi);
    }


    public async Task<bool> GiderEkle(GiderDto dto)
    {
        var gider = new Gider
        {
            GiderKategoriId = dto.GiderKategoriId.Value,
            GiderAciklama = dto.Aciklama,
            Miktar = dto.Tutar,
            OdemeTipiId = dto.OdemeYöntemiId.Value,
            Tarih = dto.OlusturmaTarihi
        };

        await _giderler.AddAsync(gider);

        var sonuc = await _context.SaveChangesAsync();
        return sonuc > 0;
    }

    public async Task Delete(int id)
    {
        var gider = _giderler.AsNoTracking().FirstOrDefault(g => g.GiderId == id);

        if (gider == null)
            return;

        _giderler.Remove(gider);
        await _context.SaveChangesAsync();
    }
    public async Task<bool> GiderGuncelle(GiderDto dto)
    {
        _giderler.Update(new Gider
        {
            GiderId = dto.Id,
            GiderKategoriId = dto.GiderKategoriId.Value,
            GiderAciklama = dto.Aciklama,
            Miktar = dto.Tutar,
            OdemeTipiId = dto.OdemeYöntemiId.Value,
            Tarih = dto.OlusturmaTarihi
        });
        var sonuc = await _context.SaveChangesAsync();

        return sonuc > 0;

    }

    public async Task<Decimal> GetTotalGider()
    {
        return await _giderler.SumAsync(g => g.Miktar);
    }
    public async Task<decimal> GetTotalGiderByDateRange(DateTime? startDate = null, DateTime? endDate = null)
    {
        DateTime baslangic = startDate ?? DateTime.Today;
        DateTime bitis = endDate ?? DateTime.Today.AddDays(1).AddTicks(-1);

        return await _giderler
            .Where(g => g.Tarih >= baslangic && g.Tarih <= bitis)
            .SumAsync(g => g.Miktar);
    }

    public async Task<decimal> GetNakitGider()
    {
        return await _giderler
            .Where(g => g.OdemeTipiId == 2)
            .SumAsync(g => g.Miktar);
    }
    public async Task<decimal> GetKartGider()
    {
        return await _giderler
      .Where(g => g.OdemeTipiId == 3)
      .SumAsync(g => g.Miktar);


    }
}
