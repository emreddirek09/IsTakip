using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using IsTakip.Enum;
using IsTakip.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IsTakip.Repositories;

/// <summary>
/// Gider işlemleri. Her metot kendi <see cref="IsTakipDbContext"/>'ini açar ve
/// kapatır; servis örneği dispose edilmez.
/// </summary>
public class GiderService
{
    private static IsTakipDbContext Yeni() => DbContextFactory.Olustur();

    public async Task<List<GiderKategoriDto>> GetAllGiderKategorileri()
    {
        using var context = Yeni();

        return await context.GiderKategorileri
            .Select(gk => new GiderKategoriDto
            {
                Id = gk.GiderKategoriId,
                GiderKategoriName = gk.GiderTuru,
                IsActive = gk.IsActive
            })
            .ToListAsync();
    }

    public async Task<(List<GiderDto> Kayitlar, int ToplamKayitSayisi)> GetAllWithDetails2(GiderDto filtreDto)
    {
        using var context = Yeni();

        int skipMiktari = (filtreDto.sayfaNumarasi - 1) * filtreDto.sayfaBasinaKayit;

        var query = context.Giderler
            .AsNoTracking()
            .GroupJoin(
                context.GiderKategorileri.AsNoTracking(),
                gider => gider.GiderKategoriId,
                kategori => kategori.GiderKategoriId,
                (gider, kategoriler) => new { Gider = gider, Kategoriler = kategoriler })
            .SelectMany(
                x => x.Kategoriler.DefaultIfEmpty(),
                (x, kategori) => new { x.Gider, Kategori = kategori })
            .GroupJoin(
                context.OdemeTipleri.AsNoTracking(),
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

        if (Oturum.RolAdi == RoleEnum.Employe.ToString())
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
    /// </summary>
    public async Task<(decimal Toplam, decimal Nakit, decimal Kart)> GetGiderOzetAsync(GiderDto filtreDto)
    {
        using var context = Yeni();

        var query = context.Giderler.AsNoTracking();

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

        if (Oturum.RolAdi == RoleEnum.Employe.ToString())
        {
            query = query.Where(g => g.UserId == Oturum.KullaniciId);
        }

        decimal toplam = await query.SumAsync(g => (decimal?)g.Miktar) ?? 0m;
        decimal nakit = await query.Where(g => g.OdemeTipiId == OdemeTipiSabiti.Nakit).SumAsync(g => (decimal?)g.Miktar) ?? 0m;
        decimal kart = await query.Where(g => g.OdemeTipiId == OdemeTipiSabiti.KrediKarti).SumAsync(g => (decimal?)g.Miktar) ?? 0m;

        return (toplam, nakit, kart);
    }

    public async Task<bool> GiderEkle(GiderDto dto)
    {
        if (LisansKontrol.LisansStatus == false)
        {
            SupportService.HataGoster("Lisans geçerli değil. Gider ekleme işlemi gerçekleştirilemez.");
            return false;
        }

        using var context = Yeni();

        var gider = new Gider
        {
            GiderKategoriId = dto.GiderKategoriId.Value,
            GiderAciklama = dto.Aciklama,
            Miktar = dto.Tutar,
            OdemeTipiId = dto.OdemeYöntemiId.Value,
            Tarih = dto.OlusturmaTarihi,
            UserId = dto.UserId
        };

        context.Giderler.Add(gider);

        int sonuc = await context.SaveChangesAsync();

        if (sonuc > 0)
        {
            Log.Information(
                "Gider eklendi. GiderId: {GiderId} | Miktar: {Miktar} | KategoriId: {KategoriId} | Kullanici: {Kullanici}",
                gider.GiderId, gider.Miktar, gider.GiderKategoriId, Oturum.KullaniciAdi);
        }

        return sonuc > 0;
    }

    public async Task<bool> Delete(int id)
    {
        if (LisansKontrol.LisansStatus == false)
        {
            SupportService.HataGoster("Lisans geçerli değil. Gider silme işlemi gerçekleştirilemez.");
            return false;
        }

        if (Oturum.RolAdi == RoleEnum.Employe.ToString())
        {
            SupportService.HataGoster("Gider silme işlemi gerçekleştiremez.");
            return false;
        }

        using var context = Yeni();

        Gider? gider = await context.Giderler.FirstOrDefaultAsync(g => g.GiderId == id);

        if (gider == null)
        {
            return false;
        }

        context.Giderler.Remove(gider);
        await context.SaveChangesAsync();

        Log.Warning(
            "Gider silindi. GiderId: {GiderId} | Miktar: {Miktar} | Tarih: {Tarih} | Kullanici: {Kullanici}",
            gider.GiderId, gider.Miktar, gider.Tarih, Oturum.KullaniciAdi);

        return true;
    }

    public async Task<bool> GiderGuncelle(GiderDto dto)
    {
        if (LisansKontrol.LisansStatus == false)
        {
            SupportService.HataGoster("Lisans geçerli değil. Gider güncelleme işlemi gerçekleştirilemez.");
            return false;
        }

        if (Oturum.RolAdi == RoleEnum.Employe.ToString())
        {
            SupportService.HataGoster("Gider güncelleme işlemi gerçekleştiremez.");
            return false;
        }

        using var context = Yeni();

        // Kaydı önce oku: UserId alanı KORUNMALI. Daha önce dto.UserId yazıldığı
        // için Admin'in düzenlediği bir çalışan kaydı Admin'e geçiyordu.
        Gider? mevcut = await context.Giderler.FirstOrDefaultAsync(g => g.GiderId == dto.Id);

        if (mevcut is null)
        {
            SupportService.HataGoster("Güncellenecek gider kaydı bulunamadı.");
            return false;
        }

        mevcut.GiderKategoriId = dto.GiderKategoriId.Value;
        mevcut.GiderAciklama = dto.Aciklama;
        mevcut.Miktar = dto.Tutar;
        mevcut.OdemeTipiId = dto.OdemeYöntemiId.Value;
        mevcut.Tarih = dto.OlusturmaTarihi;
        // mevcut.UserId korunur.

        int sonuc = await context.SaveChangesAsync();

        if (sonuc > 0)
        {
            Log.Information(
                "Gider güncellendi. GiderId: {GiderId} | Miktar: {Miktar} | Kullanici: {Kullanici}",
                dto.Id, dto.Tutar, Oturum.KullaniciAdi);
        }

        return sonuc > 0;
    }

    public async Task<decimal> GetTotalGider()
    {
        using var context = Yeni();

        return await context.Giderler
            .Select(g => g.Miktar)
            .ToplamAsync();
    }

    public async Task<decimal> GetTotalGiderByDateRange(DateTime? startDate = null, DateTime? endDate = null)
    {
        DateTime baslangic = startDate ?? DateTime.Today;
        DateTime bitis = endDate ?? DateTime.Today.AddDays(1).AddTicks(-1);

        using var context = Yeni();

        return await context.Giderler
            .Where(g => g.Tarih >= baslangic && g.Tarih <= bitis)
            .Select(g => g.Miktar)
            .ToplamAsync();
    }

    public async Task<decimal> GetNakitGider()
    {
        using var context = Yeni();

        return await context.Giderler
            .Where(g => g.OdemeTipiId == OdemeTipiSabiti.Nakit)
            .Select(g => g.Miktar)
            .ToplamAsync();
    }

    public async Task<decimal> GetKartGider()
    {
        using var context = Yeni();

        return await context.Giderler
            .Where(g => g.OdemeTipiId == OdemeTipiSabiti.KrediKarti)
            .Select(g => g.Miktar)
            .ToplamAsync();
    }
}
