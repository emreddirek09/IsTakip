using Betalgo.Ranul.OpenAI.ObjectModels.RealtimeModels;
using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using IsTakip.Enum;
using IsTakip.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Graph.Drives.Item.Items.Item.Workbook.Functions.IsNumber;

namespace IsTakip.Repositories;

public class GelirService
{
    private readonly IsTakipDbContext _context;
    private readonly DbSet<MusteriBilgileri> _musteriler;
    private readonly DbSet<MusteriHakkinda> _musteriHakkindas;
    private readonly DbSet<Gelir> _gelirler;

    public GelirService()
    {
        _context = DbContextFactory.Olustur();

        _musteriler = _context.MusteriBilgileri;
        _gelirler = _context.Gelirler;
        _musteriHakkindas = _context.MusteriHakkindalar;
    }

    public async Task<(List<GelirListeDto> Kayitlar, int ToplamKayitSayisi)> GetSayfaliGelirler(GelirFiltreDto filtreDto)
    {
        var query = _gelirler
            .AsNoTracking()
            // Müşteri LEFT JOIN
            .GroupJoin(
                _musteriler.AsNoTracking(),
                gelir => gelir.MusteriId,
                musteri => musteri.MusteriBilgileriId,
                (gelir, musteriler) => new { Gelir = gelir, Musteriler = musteriler })
            .SelectMany(
                x => x.Musteriler.DefaultIfEmpty(),
                (x, musteri) => new { x.Gelir, Musteri = musteri })

            // Araç tipi ID üzerinden LEFT JOIN
            .GroupJoin(
                _context.AracTipleri.AsNoTracking(),
                x => x.Gelir.AracTürüId,
                arac => arac.AracTipiId,
                (x, araclar) => new { x.Gelir, x.Musteri, Araclar = araclar })
            .SelectMany(
                x => x.Araclar.DefaultIfEmpty(),
                (x, arac) => new { x.Gelir, x.Musteri, Arac = arac })

            // Ödeme yöntemi ID üzerinden LEFT JOIN
            .GroupJoin(
                _context.OdemeTipleri.AsNoTracking(),
                x => x.Gelir.OdemeYöntemiId,
                odeme => odeme.OdemeTipiId,
                (x, odemeler) => new { x.Gelir, x.Musteri, x.Arac, Odemeler = odemeler })
            .SelectMany(
                x => x.Odemeler.DefaultIfEmpty(),
                (x, odeme) => new GelirListeDto
                {
                    Id = x.Gelir.GelirId,
                    Tarih = x.Gelir.Tarih,

                    AracTuruId = x.Gelir.AracTürüId,
                    OdemeYontemiId = x.Gelir.OdemeYöntemiId,

                    MusteriAdi = x.Musteri != null ? x.Musteri.MusteriAdı : "Müşteri bulunamadı",
                    MusteriTelefon = x.Musteri != null ? x.Musteri.MusteriTelefon.ToString() : "Müşteri telefonu bulunamadı",
                    AracTuru = x.Arac != null ? x.Arac.AracTipiName : "Araç tipi bulunamadı",
                    YapilanIslem = x.Gelir.YapılanIslem,
                    OdemeYontemi = odeme != null ? odeme.OdemeTipiName : "Ödeme tipi bulunamadı",
                    Plaka = x.Gelir.Plaka,
                    Tutar = x.Gelir.Tutar,
                    UserId = x.Gelir.UserId

                });

        if (!string.IsNullOrEmpty(filtreDto.MusteriAdi))
        {
            query = query.Where(x => x.MusteriAdi.Contains(filtreDto.MusteriAdi));
        }

        if (filtreDto.AracTuru.HasValue)
        {
            query = query.Where(x => x.AracTuruId == filtreDto.AracTuru.Value);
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
        if (Oturum.RolAdi == Enum.RoleEnum.Employe.ToString())
        {
            query = query.Where(x => x.UserId == Oturum.KullaniciId);
        }

        var toplamKayitSayisi = await query.CountAsync();
        int skipMiktari = (filtreDto.sayfaNumarasi - 1) * filtreDto.sayfaBasinaKayit;

        var kayitlar = await query
            .OrderByDescending(x => x.Tarih)
            .Skip(skipMiktari)
            .Take(filtreDto.sayfaBasinaKayit)
            .ToListAsync();

        return (kayitlar, toplamKayitSayisi);
    }



    public async Task Delete(int id)
    {
        if (LisansKontrol.LisansStatus == false)
        {
            SupportService.HataGoster("Lisans geçerli değil. Gelir silme işlemi gerçekleştirilemez.");
            return;
        }
        if (Oturum.RolAdi == Enum.RoleEnum.Employe.ToString())
        {
            SupportService.HataGoster("Gelir silme işlemi gerçekleştiremez.");
            return;
        }

        var gelir = _gelirler.AsNoTracking().FirstOrDefault(g => g.GelirId == id);

        if (gelir == null)
            return;

        _gelirler.Remove(gelir);
        await _context.SaveChangesAsync();
    }
    public async Task<MusteriBilgileri?> GetByMusteri(string musteriadi, string musteriTelefon)
    {
        try
        {
            return await
                _musteriler
                .AsNoTracking()
                .FirstOrDefaultAsync(m =>
                m.MusteriAdı == musteriadi &&
                m.MusteriTelefon == musteriTelefon);

        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<bool> Add(GelirDto dto)
    {
        if (LisansKontrol.LisansStatus == false)
        {
            SupportService.HataGoster("Lisans geçerli değil. Gelir ekleme işlemi gerçekleştirilemez.");
            return false;
        }


        var musteri = await GetByMusteri(dto.MusteriAdı, dto.MusteriTelefon); //burada sorgulama sırasında musteri bilgileri yoksa yeni müşteri ekleniyor.
                                                                              //Eğer müşteri bilgileri varsa mevcut müşteri kullanılıyor. AsNoTracking yapıyoruz

        if (musteri == null)
        {
            musteri = new MusteriBilgileri
            {
                MusteriAdı = dto.MusteriAdı,
                MusteriTelefon = dto.MusteriTelefon,
                MusteriAdres = dto.MusteriAdres
            };

            var res = await _musteriler.AddAsync(musteri);

            await _context.SaveChangesAsync(); // Müşteri Id yi almak için yapılması zorunlu
        }

        var gelir = new Gelir
        {
            Tutar = dto.Tutar,
            AracTürüId = dto.AracTürüId,
            MusteriId = musteri.MusteriBilgileriId,
            OdemeYöntemiId = dto.OdemeYöntemiId,
            Plaka = dto.Plaka,
            YapılanIslem = dto.YapılanIslem,
            Tarih = dto.OlusturmaTarihi,
            UserId = dto.UserId
        };

        await _gelirler.AddAsync(gelir);

        if (!string.IsNullOrEmpty(dto.MusteriHakkinda))
        {
            await _musteriHakkindas.AddAsync(new MusteriHakkinda
            {
                MusteriId = musteri.MusteriBilgileriId,
                MusteriHakkindaBilgi = dto.MusteriHakkinda
            });
        }

        var sonuc = await _context.SaveChangesAsync();
        return sonuc > 0;
    }


    public async Task<bool> Update(GelirDto dto)
    {
        if (LisansKontrol.LisansStatus == false)
        {
            SupportService.HataGoster("Lisans geçerli değil. Gelir güncelleme işlemi gerçekleştirilemez.");
            return false;
        }
        else if (Oturum.RolAdi == Enum.RoleEnum.Employe.ToString())
        {
            SupportService.HataGoster("Gelir güncelleme işlemi gerçekleştiremez.");
            return false;
        }

        var mevcutMusteri = await _musteriler.FirstOrDefaultAsync(m => m.MusteriBilgileriId == dto.MusteriId);
        if (mevcutMusteri == null)
        {
            SupportService.HataGoster("Güncellenecek müşteri kaydı bulunamadı.");
            return false;
        }

        var mevcutGelir = await _gelirler.FirstOrDefaultAsync(g => g.GelirId == dto.Id);
        if (mevcutGelir == null)
        {
            SupportService.HataGoster("Güncellenecek gelir kaydı bulunamadı.");
            return false;
        }

        mevcutMusteri.MusteriAdı = dto.MusteriAdı;
        mevcutMusteri.MusteriTelefon = dto.MusteriTelefon;
        mevcutMusteri.MusteriAdres = dto.MusteriAdres;

        mevcutGelir.Tutar = dto.Tutar;
        mevcutGelir.AracTürüId = dto.AracTürüId;
        mevcutGelir.OdemeYöntemiId = dto.OdemeYöntemiId;
        mevcutGelir.Plaka = dto.Plaka;
        mevcutGelir.YapılanIslem = dto.YapılanIslem;
        mevcutGelir.Tarih = dto.OlusturmaTarihi;
        mevcutGelir.MusteriId = dto.MusteriId;
        // mevcutGelir.UserId korunur

        var sonuc = await _context.SaveChangesAsync();

        return sonuc > 0;
    }


    public async Task<decimal> TumGelir()
    {
        return await _gelirler
            .Select(g => g.Tutar)
            .ToplamAsync();
    }
    public async Task<decimal> NakitGelir()
    {
        return await _gelirler
            .Where(g => g.OdemeYöntemiId == 2)
            .Select(g => g.Tutar)
            .ToplamAsync();
    }
    public async Task<decimal> KartGelir()
    {
        return await _gelirler
            .Where(g => g.OdemeYöntemiId == 3)
            .Select(g => g.Tutar)
            .ToplamAsync();
    }
}