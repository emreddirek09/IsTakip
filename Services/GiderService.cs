
using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using IsTakip.Enum;
using IsTakip.Services;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Repositories;

public class GiderService
{

    private readonly IsTakipDbContext _context;
    private readonly DbSet<GiderKategori> _giderKategoriler;
    private readonly DbSet<Gider> _giderler;
    public GiderService()
    {
        _context = DbContextFactory.Olustur();
        _giderKategoriler = _context.GiderKategorileri;
        _giderler = _context.Giderler;

    }
    public async Task<List<GiderKategoriDto>> GetAllGiderKategorileri()
    {

        return await _giderKategoriler.Select(gk => new GiderKategoriDto
        {
            Id = gk.GiderKategoriId,
            GiderKategoriName = gk.GiderTuru,
            IsActive = gk.IsActive
        }).ToListAsync();
    }


    public async Task<(List<GiderDto> Kayitlar, int ToplamKayitSayisi)> GetAllWithDetails2(GiderDto filtreDto)
    {

        var skipMiktari = (filtreDto.sayfaNumarasi - 1) * filtreDto.sayfaBasinaKayit;


        var query = _giderler
            .AsNoTracking()


            .GroupJoin(
                _context.GiderKategorileri.AsNoTracking(),
                gider => gider.GiderKategoriId,
                kategori => kategori.GiderKategoriId,
                (gider, kategoriler) => new { Gider = gider, Kategoriler = kategoriler })
            .SelectMany(
                x => x.Kategoriler.DefaultIfEmpty(),
                (x, kategori) => new { x.Gider, Kategori = kategori })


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
                    GiderKategoriId = x.Gider.GiderKategoriId,
                    OdemeYöntemiId = x.Gider.OdemeTipiId,
                    GiderKategoriName = x.Kategori != null ? x.Kategori.GiderTuru : "Kategori bulunamadı",
                    Aciklama = x.Gider.GiderAciklama,
                    OdemeYöntemiName = odeme != null ? DilService.Cevir(odeme.OdemeTipiName) : "Ödeme tipi bulunamadı",
                    Tutar = x.Gider.Miktar,
                    UserId = x.Gider.UserId
                });

        if (!string.IsNullOrEmpty(filtreDto.GiderKategoriId.ToString()))
        {
            query = query.Where(x => x.GiderKategoriId == filtreDto.GiderKategoriId);
        }


        if (filtreDto.OdemeYöntemiId.HasValue)
        {
            query = query.Where(x => x.OdemeYöntemiId == filtreDto.OdemeYöntemiId.Value);
        }

        if (!string.IsNullOrEmpty(filtreDto.Aciklama))
        {
            query = query.Where(x => x.Aciklama != null && x.Aciklama.Contains(filtreDto.Aciklama));
        }
        if (Oturum.RolAdi == Enum.RoleEnum.Employe.ToString())
        {
            query = query.Where(x => x.UserId == Oturum.KullaniciId);
        }

        int toplamKayitSayisi = await query.CountAsync();

        var kayitlar = await query
            .OrderByDescending(x => x.OlusturmaTarihi)
            .Skip(skipMiktari)
            .Take(filtreDto.sayfaBasinaKayit)
            .ToListAsync();

        return (kayitlar, toplamKayitSayisi);
    }

    /// <summary>
    /// Rapor ekranındaki filtreye göre toplam / nakit / kredi kartı gider tutarlarını döndürür.
    /// PDF ve Excel dışa aktarımındaki özet kartları için kullanılır.
    /// </summary>
    public async Task<(decimal Toplam, decimal Nakit, decimal Kart)> GetGiderOzetAsync(GiderDto filtreDto)
    {
        var query = _giderler.AsNoTracking();

        if (filtreDto.GiderKategoriId.HasValue)
        {
            query = query.Where(g => g.GiderKategoriId == filtreDto.GiderKategoriId.Value);
        }

        if (filtreDto.OdemeYöntemiId.HasValue)
        {
            query = query.Where(g => g.OdemeTipiId == filtreDto.OdemeYöntemiId.Value);
        }

        if (!string.IsNullOrEmpty(filtreDto.Aciklama))
        {
            query = query.Where(g => g.GiderAciklama.Contains(filtreDto.Aciklama));
        }

        if (Oturum.RolAdi == Enum.RoleEnum.Employe.ToString())
        {
            query = query.Where(g => g.UserId == Oturum.KullaniciId);
        }

        decimal toplam = await query.SumAsync(g => (decimal?)g.Miktar) ?? 0m;
        decimal nakit = await query.Where(g => g.OdemeTipiId == 2).SumAsync(g => (decimal?)g.Miktar) ?? 0m;
        decimal kart = await query.Where(g => g.OdemeTipiId == 3).SumAsync(g => (decimal?)g.Miktar) ?? 0m;

        return (toplam, nakit, kart);
    }


    public async Task<bool> GiderEkle(GiderDto dto)
    {
        if (LisansKontrol.LisansStatus == false)
        {
            SupportService.HataGoster("Lisans geçerli değil. Gider ekleme işlemi gerçekleştirilemez.");
            return false;
        }


        var gider = new Gider
        {
            GiderKategoriId = dto.GiderKategoriId.Value,
            GiderAciklama = dto.Aciklama,
            Miktar = dto.Tutar,
            OdemeTipiId = dto.OdemeYöntemiId.Value,
            Tarih = dto.OlusturmaTarihi,
            UserId = dto.UserId
        };

        await _giderler.AddAsync(gider);

        var sonuc = await _context.SaveChangesAsync();
        return sonuc > 0;
    }

    public async Task<bool> Delete(int id)
    {
        if (LisansKontrol.LisansStatus == false)
        {
            SupportService.HataGoster("Lisans geçerli değil. Gider silme işlemi gerçekleştirilemez.");
            return false;
        }
        else if (Oturum.RolAdi == Enum.RoleEnum.Employe.ToString())
        {
            SupportService.HataGoster("Gider silme işlemi gerçekleştiremez.");
            return false;
        }

        var gider = _giderler.AsNoTracking().FirstOrDefault(g => g.GiderId == id);

        if (gider == null)
            return false;

        _giderler.Remove(gider);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<bool> GiderGuncelle(GiderDto dto)
    {
        if (LisansKontrol.LisansStatus == false)
        {
            SupportService.HataGoster("Lisans geçerli değil. Gider güncelleme işlemi gerçekleştirilemez.");
            return false;
        }
        else if (Oturum.RolAdi == Enum.RoleEnum.Employe.ToString())
        {
            SupportService.HataGoster("Gider güncelleme işlemi gerçekleştiremez.");
            return false;
        }


        _giderler.Update(new Gider
        {
            GiderId = dto.Id,
            GiderKategoriId = dto.GiderKategoriId.Value,
            GiderAciklama = dto.Aciklama,
            Miktar = dto.Tutar,
            OdemeTipiId = dto.OdemeYöntemiId.Value,
            Tarih = dto.OlusturmaTarihi,
            UserId = dto.UserId
        });
        var sonuc = await _context.SaveChangesAsync();

        return sonuc > 0;

    }

    public async Task<Decimal> GetTotalGider()
    {
        return await _giderler
            .Select(g => g.Miktar)
            .ToplamAsync();
    }
    public async Task<decimal> GetTotalGiderByDateRange(DateTime? startDate = null, DateTime? endDate = null)
    {
        DateTime baslangic = startDate ?? DateTime.Today;
        DateTime bitis = endDate ?? DateTime.Today.AddDays(1).AddTicks(-1);

        return await _giderler
            .Where(g => g.Tarih >= baslangic && g.Tarih <= bitis)
            .Select(g => g.Miktar)
            .ToplamAsync();
    }

    public async Task<decimal> GetNakitGider()
    {
        return await _giderler
            .Where(g => g.OdemeTipiId == 2)
            .Select(g => g.Miktar)
            .ToplamAsync();
    }
    public async Task<decimal> GetKartGider()
    {
        return await _giderler
            .Where(g => g.OdemeTipiId == 3)
            .Select(g => g.Miktar)
            .ToplamAsync();
    }
}
