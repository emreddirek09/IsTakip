using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using IsTakip.Enum;
using IsTakip.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IsTakip.Repositories;

/// <summary>
/// Gelir işlemleri.
///
/// <b>Yaşam döngüsü kuralı:</b> her genel metot kendi <see cref="IsTakipDbContext"/>'ini
/// açar ve <c>using</c> ile kapatır. Servis örneği HIÇBİR yerde dispose edilmez ve
/// uzun ömürlü tutulabilir. Böylece "Cannot access a disposed context" ve
/// "The connection is closed" hataları oluşamaz.
/// </summary>
public class GelirService
{
    private static IsTakipDbContext Yeni() => DbContextFactory.Olustur();

    public async Task<(List<GelirListeDto> Kayitlar, int ToplamKayitSayisi)> GetSayfaliGelirler(GelirFiltreDto filtreDto)
    {
        using var context = Yeni();

        var query = context.Gelirler
            .AsNoTracking()
            // Müşteri LEFT JOIN
            .GroupJoin(
                context.MusteriBilgileri.AsNoTracking(),
                gelir => gelir.MusteriId,
                musteri => musteri.MusteriBilgileriId,
                (gelir, musteriler) => new { Gelir = gelir, Musteriler = musteriler })
            .SelectMany(
                x => x.Musteriler.DefaultIfEmpty(),
                (x, musteri) => new { x.Gelir, Musteri = musteri })

            // Gelir türü ID üzerinden LEFT JOIN
            .GroupJoin(
                context.GelirTurleri.AsNoTracking(),
                x => x.Gelir.GelirTuruId,
                gelirTuru => gelirTuru.GelirTuruId,
                (x, gelirTurleri) => new { x.Gelir, x.Musteri, GelirTurleri = gelirTurleri })
            .SelectMany(
                x => x.GelirTurleri.DefaultIfEmpty(),
                (x, gelirTuru) => new { x.Gelir, x.Musteri, GelirTuru = gelirTuru })

            // Ödeme yöntemi ID üzerinden LEFT JOIN
            .GroupJoin(
                context.OdemeTipleri.AsNoTracking(),
                x => x.Gelir.OdemeYöntemiId,
                odeme => odeme.OdemeTipiId,
                (x, odemeler) => new { x.Gelir, x.Musteri, x.GelirTuru, Odemeler = odemeler })
            .SelectMany(
                x => x.Odemeler.DefaultIfEmpty(),
                (x, odeme) => new GelirListeDto
                {
                    Id = x.Gelir.GelirId,
                    Tarih = x.Gelir.Tarih,

                    GelirTuruId = x.Gelir.GelirTuruId,
                    OdemeYontemiId = x.Gelir.OdemeYöntemiId,

                    MusteriAdi = x.Musteri != null ? x.Musteri.MusteriAdı : "Müşteri bulunamadı",
                    MusteriTelefon = x.Musteri != null ? x.Musteri.MusteriTelefon.ToString() : "Müşteri telefonu bulunamadı",
                    GelirTuru = x.GelirTuru != null ? x.GelirTuru.GelirTuruName : "Gelir türü bulunamadı",
                    YapilanIslem = x.Gelir.YapılanIslem,
                    OdemeYontemi = odeme != null ? DilService.Cevir(odeme.OdemeTipiName) : "Ödeme tipi bulunamadı",
                    Plaka = x.Gelir.Plaka,
                    Tutar = x.Gelir.Tutar,
                    UserId = x.Gelir.UserId
                });

        if (!string.IsNullOrEmpty(filtreDto.MusteriAdi))
        {
            query = query.Where(x => x.MusteriAdi.Contains(filtreDto.MusteriAdi));
        }

        if (filtreDto.GelirTuru.HasValue)
        {
            query = query.Where(x => x.GelirTuruId == filtreDto.GelirTuru.Value);
        }

        if (filtreDto.OdemeYontemi.HasValue)
        {
            query = query.Where(x => x.OdemeYontemiId == filtreDto.OdemeYontemi.Value);
        }

        if (!string.IsNullOrEmpty(filtreDto.YapilanIslem))
        {
            query = query.Where(x => x.YapilanIslem.Contains(filtreDto.YapilanIslem));
        }

        if (!string.IsNullOrEmpty(filtreDto.Plaka))
        {
            query = query.Where(x => x.Plaka.Contains(filtreDto.Plaka));
        }

        if (Oturum.RolAdi == RoleEnum.Employe.ToString())
        {
            query = query.Where(x => x.UserId == Oturum.KullaniciId);
        }

        int toplamKayitSayisi = await query.CountAsync();
        int skipMiktari = (filtreDto.sayfaNumarasi - 1) * filtreDto.sayfaBasinaKayit;

        var kayitlar = await query
            .OrderByDescending(x => x.Tarih)
            .Skip(skipMiktari)
            .Take(filtreDto.sayfaBasinaKayit)
            .ToListAsync();

        return (kayitlar, toplamKayitSayisi);
    }

    /// <summary>
    /// Rapor ekranındaki filtreye göre toplam / nakit / kredi kartı tutarlarını döndürür.
    /// PDF ve Excel dışa aktarımındaki özet kartları için kullanılır.
    /// </summary>
    public async Task<(decimal Toplam, decimal Nakit, decimal Kart)> GetGelirOzetAsync(GelirFiltreDto filtreDto)
    {
        using var context = Yeni();

        var query = context.Gelirler.AsNoTracking();

        if (!string.IsNullOrEmpty(filtreDto.MusteriAdi))
        {
            query = query.Where(g => g.Musteri.MusteriAdı.Contains(filtreDto.MusteriAdi));
        }

        if (filtreDto.GelirTuru.HasValue)
        {
            query = query.Where(g => g.GelirTuruId == filtreDto.GelirTuru.Value);
        }

        if (filtreDto.OdemeYontemi.HasValue)
        {
            query = query.Where(g => g.OdemeYöntemiId == filtreDto.OdemeYontemi.Value);
        }

        if (!string.IsNullOrEmpty(filtreDto.YapilanIslem))
        {
            query = query.Where(g => g.YapılanIslem.Contains(filtreDto.YapilanIslem));
        }

        if (!string.IsNullOrEmpty(filtreDto.Plaka))
        {
            query = query.Where(g => g.Plaka.Contains(filtreDto.Plaka));
        }

        if (Oturum.RolAdi == RoleEnum.Employe.ToString())
        {
            query = query.Where(g => g.UserId == Oturum.KullaniciId);
        }

        decimal toplam = await query.SumAsync(g => (decimal?)g.Tutar) ?? 0m;
        decimal nakit = await query.Where(g => g.OdemeYöntemiId == OdemeTipiSabiti.Nakit).SumAsync(g => (decimal?)g.Tutar) ?? 0m;
        decimal kart = await query.Where(g => g.OdemeYöntemiId == OdemeTipiSabiti.KrediKarti).SumAsync(g => (decimal?)g.Tutar) ?? 0m;

        return (toplam, nakit, kart);
    }

    public async Task Delete(int id)
    {
        if (LisansKontrol.LisansStatus == false)
        {
            SupportService.HataGoster("Lisans geçerli değil. Gelir silme işlemi gerçekleştirilemez.");
            return;
        }

        if (Oturum.RolAdi == RoleEnum.Employe.ToString())
        {
            SupportService.HataGoster("Gelir silme işlemi gerçekleştiremez.");
            return;
        }

        using var context = Yeni();

        // İzlemeli sorgu: Remove takip edilen kaydı ister.
        Gelir? gelir = await context.Gelirler.FirstOrDefaultAsync(g => g.GelirId == id);

        if (gelir == null)
        {
            return;
        }

        context.Gelirler.Remove(gelir);
        await context.SaveChangesAsync();

        Log.Warning(
            "Gelir silindi. GelirId: {GelirId} | Tutar: {Tutar} | Tarih: {Tarih} | Kullanici: {Kullanici}",
            gelir.GelirId, gelir.Tutar, gelir.Tarih, Oturum.KullaniciAdi);

        SupportService.BilgiGoster(
            IsTakip.Services.DilService.Cevir("Kayıt silindi.")
        );
    }

    public async Task<MusteriBilgileri?> GetByMusteri(string musteriadi, string musteriTelefon)
    {
        using var context = Yeni();

        return await context.MusteriBilgileri
            .AsNoTracking()
            .FirstOrDefaultAsync(m =>
                m.MusteriAdı == musteriadi &&
                m.MusteriTelefon == musteriTelefon);
    }

    public async Task<bool> Add(GelirDto dto)
    {
        if (LisansKontrol.LisansStatus == false)
        {
            SupportService.HataGoster("Lisans geçerli değil. Gelir ekleme işlemi gerçekleştirilemez.");
            return false;
        }

        using var context = Yeni();

        // Müşteri ad + telefonla aranır; yoksa yeni müşteri oluşturulur.
        MusteriBilgileri? musteri = await context.MusteriBilgileri
            .FirstOrDefaultAsync(m =>
                m.MusteriAdı == dto.MusteriAdı &&
                m.MusteriTelefon == dto.MusteriTelefon);

        if (musteri == null)
        {
            musteri = new MusteriBilgileri
            {
                MusteriAdı = dto.MusteriAdı,
                MusteriTelefon = dto.MusteriTelefon,
                MusteriAdres = dto.MusteriAdres
            };

            context.MusteriBilgileri.Add(musteri);

            await context.SaveChangesAsync(); // Müşteri Id'yi almak için zorunlu
        }

        var gelir = new Gelir
        {
            Tutar = dto.Tutar,
            GelirTuruId = dto.GelirTuruId,
            MusteriId = musteri.MusteriBilgileriId,
            OdemeYöntemiId = dto.OdemeYöntemiId,
            Plaka = dto.Plaka,
            YapılanIslem = dto.YapılanIslem,
            Tarih = dto.OlusturmaTarihi,
            UserId = dto.UserId
        };

        context.Gelirler.Add(gelir);

        if (!string.IsNullOrEmpty(dto.MusteriHakkinda))
        {
            context.MusteriHakkindalar.Add(new MusteriHakkinda
            {
                MusteriId = musteri.MusteriBilgileriId,
                MusteriHakkindaBilgi = dto.MusteriHakkinda
            });
        }

        int sonuc = await context.SaveChangesAsync();

        if (sonuc > 0)
        {
            Log.Information(
                "Gelir eklendi. GelirId: {GelirId} | Tutar: {Tutar} | MusteriId: {MusteriId} | Kullanici: {Kullanici}",
                gelir.GelirId, gelir.Tutar, gelir.MusteriId, Oturum.KullaniciAdi);
        }

        return sonuc > 0;
    }

    public async Task<bool> Update(GelirDto dto)
    {
        if (LisansKontrol.LisansStatus == false)
        {
            SupportService.HataGoster("Lisans geçerli değil. Gelir güncelleme işlemi gerçekleştirilemez.");
            return false;
        }

        if (Oturum.RolAdi == RoleEnum.Employe.ToString())
        {
            SupportService.HataGoster("Gelir güncelleme işlemi gerçekleştiremez.");
            return false;
        }

        using var context = Yeni();

        MusteriBilgileri? mevcutMusteri =
            await context.MusteriBilgileri.FirstOrDefaultAsync(m => m.MusteriBilgileriId == dto.MusteriId);

        if (mevcutMusteri == null)
        {
            SupportService.HataGoster("Güncellenecek müşteri kaydı bulunamadı.");
            return false;
        }

        Gelir? mevcutGelir =
            await context.Gelirler.FirstOrDefaultAsync(g => g.GelirId == dto.Id);

        if (mevcutGelir == null)
        {
            SupportService.HataGoster("Güncellenecek gelir kaydı bulunamadı.");
            return false;
        }

        mevcutMusteri.MusteriAdı = dto.MusteriAdı;
        mevcutMusteri.MusteriTelefon = dto.MusteriTelefon;
        mevcutMusteri.MusteriAdres = dto.MusteriAdres;

        mevcutGelir.Tutar = dto.Tutar;
        mevcutGelir.GelirTuruId = dto.GelirTuruId;
        mevcutGelir.OdemeYöntemiId = dto.OdemeYöntemiId;
        mevcutGelir.Plaka = dto.Plaka;
        mevcutGelir.YapılanIslem = dto.YapılanIslem;
        mevcutGelir.Tarih = dto.OlusturmaTarihi;
        mevcutGelir.MusteriId = dto.MusteriId;
        // mevcutGelir.UserId korunur — kaydı kimin girdiği değişmez.

        int sonuc = await context.SaveChangesAsync();

        if (sonuc > 0)
        {
            Log.Information(
                "Gelir güncellendi. GelirId: {GelirId} | Tutar: {Tutar} | Kullanici: {Kullanici}",
                mevcutGelir.GelirId, mevcutGelir.Tutar, Oturum.KullaniciAdi);
        }

        return sonuc > 0;
    }

    public async Task<decimal> TumGelir()
    {
        using var context = Yeni();

        return await context.Gelirler
            .Select(g => g.Tutar)
            .ToplamAsync();
    }

    public async Task<decimal> NakitGelir()
    {
        using var context = Yeni();

        return await context.Gelirler
            .Where(g => g.OdemeYöntemiId == OdemeTipiSabiti.Nakit)
            .Select(g => g.Tutar)
            .ToplamAsync();
    }

    public async Task<decimal> KartGelir()
    {
        using var context = Yeni();

        return await context.Gelirler
            .Where(g => g.OdemeYöntemiId == OdemeTipiSabiti.KrediKarti)
            .Select(g => g.Tutar)
            .ToplamAsync();
    }
}
