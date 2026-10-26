using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Repositories;

public class GelirService
{
    private readonly IsTakipDbContext _context;
    private readonly DbSet<MusteriBilgileri> _musteriler;
    private readonly DbSet<MusteriHakkinda> _musteriHakkindas;
    private readonly DbSet<Gelir> _gelirler;

    public GelirService()
    {
        _context = new IsTakipDbContext();

        _musteriler = _context.MusteriBilgileri;
        _gelirler = _context.Gelirler;
        _musteriHakkindas = _context.MusteriHakkindalar;
    }
    public async Task<List<GelirListeDto>> GetAllWithDetails()
    {
        return await _gelirler
            .AsNoTracking()

            // Müşteri LEFT JOIN
            .GroupJoin(
                _musteriler.AsNoTracking(),
                gelir => gelir.MusteriId,
                musteri => musteri.MusteriBilgileriId,
                (gelir, musteriler) => new
                {
                    Gelir = gelir,
                    Musteriler = musteriler
                })
            .SelectMany(
                x => x.Musteriler.DefaultIfEmpty(),
                (x, musteri) => new
                {
                    x.Gelir,
                    Musteri = musteri
                })

            // Araç tipi ID üzerinden LEFT JOIN
            .GroupJoin(
                _context.AracTipleri.AsNoTracking(),
                x => x.Gelir.AracTürüId,
                arac => arac.AracTipiId,
                (x, araclar) => new
                {
                    x.Gelir,
                    x.Musteri,
                    Araclar = araclar
                })
            .SelectMany(
                x => x.Araclar.DefaultIfEmpty(),
                (x, arac) => new
                {
                    x.Gelir,
                    x.Musteri,
                    Arac = arac
                })

            // Ödeme yöntemi ID üzerinden LEFT JOIN
            .GroupJoin(
                _context.OdemeTipleri.AsNoTracking(),
                x => x.Gelir.OdemeYöntemiId,
                odeme => odeme.OdemeTipiId,
                (x, odemeler) => new
                {
                    x.Gelir,
                    x.Musteri,
                    x.Arac,
                    Odemeler = odemeler
                })
            .SelectMany(
                x => x.Odemeler.DefaultIfEmpty(),
                (x, odeme) => new GelirListeDto
                {
                    Id = x.Gelir.GelirId,
                    Tarih = x.Gelir.Tarih,

                    MusteriAdi = x.Musteri != null
                        ? x.Musteri.MusteriAdı
                        : "Müşteri bulunamadı",

                    MusteriTelefon = x.Musteri != null
                        ? x.Musteri.MusteriTelefon.ToString()
                        : "Müşteri telefonu bulunamadı",

                    AracTuru = x.Arac != null
                        ? x.Arac.AracTipiName
                        : "Araç tipi bulunamadı",

                    YapilanIslem = x.Gelir.YapılanIslem,

                    OdemeYontemi = odeme != null
                        ? odeme.OdemeTipiName
                        : "Ödeme tipi bulunamadı",

                    Plaka = x.Gelir.Plaka,
                    Tutar = x.Gelir.Tutar
                })
            .OrderByDescending(x => x.Tarih)
            .ToListAsync();
    }
    public async Task<(List<GelirListeDto> Kayitlar, int ToplamKayitSayisi)> GetSayfaliGelirler(int sayfaNumarasi, int sayfaBasinaKayit)
    { 
        int toplamKayitSayisi = await _gelirler.CountAsync(); 
        int skipMiktari = (sayfaNumarasi - 1) * sayfaBasinaKayit; 
        var kayitlar = await _gelirler
            .AsNoTracking()
            // Müşteri LEFT JOIN
            .GroupJoin(
                _musteriler.AsNoTracking(),
                gelir => gelir.MusteriId,
                musteri => musteri.MusteriBilgileriId,
                (gelir, musteriler) => new
                {
                    Gelir = gelir,
                    Musteriler = musteriler
                })
            .SelectMany(
                x => x.Musteriler.DefaultIfEmpty(),
                (x, musteri) => new
                {
                    x.Gelir,
                    Musteri = musteri
                })

            // Araç tipi ID üzerinden LEFT JOIN
            .GroupJoin(
                _context.AracTipleri.AsNoTracking(),
                x => x.Gelir.AracTürüId,
                arac => arac.AracTipiId,
                (x, araclar) => new
                {
                    x.Gelir,
                    x.Musteri,
                    Araclar = araclar
                })
            .SelectMany(
                x => x.Araclar.DefaultIfEmpty(),
                (x, arac) => new
                {
                    x.Gelir,
                    x.Musteri,
                    Arac = arac
                })

            // Ödeme yöntemi ID üzerinden LEFT JOIN
            .GroupJoin(
                _context.OdemeTipleri.AsNoTracking(),
                x => x.Gelir.OdemeYöntemiId,
                odeme => odeme.OdemeTipiId,
                (x, odemeler) => new
                {
                    x.Gelir,
                    x.Musteri,
                    x.Arac,
                    Odemeler = odemeler
                })
            .SelectMany(
                x => x.Odemeler.DefaultIfEmpty(),
                (x, odeme) => new GelirListeDto
                {
                    Id = x.Gelir.GelirId,
                    Tarih = x.Gelir.Tarih,

                    MusteriAdi = x.Musteri != null
                        ? x.Musteri.MusteriAdı
                        : "Müşteri bulunamadı",

                    MusteriTelefon = x.Musteri != null
                        ? x.Musteri.MusteriTelefon.ToString()
                        : "Müşteri telefonu bulunamadı",

                    AracTuru = x.Arac != null
                        ? x.Arac.AracTipiName
                        : "Araç tipi bulunamadı",

                    YapilanIslem = x.Gelir.YapılanIslem,

                    OdemeYontemi = odeme != null
                        ? odeme.OdemeTipiName
                        : "Ödeme tipi bulunamadı",

                    Plaka = x.Gelir.Plaka,
                    Tutar = x.Gelir.Tutar
                })
            .OrderByDescending(x => x.Tarih)
            .Skip(skipMiktari)
            .Take(sayfaBasinaKayit)
            .ToListAsync();

        return (kayitlar, toplamKayitSayisi);
    }
    public async Task Delete(int id)
    {
        var gelir = _gelirler.AsNoTracking().FirstOrDefault(g => g.GelirId == id);

        if (gelir == null)
            return;

        _gelirler.Remove(gelir);
        await _context.SaveChangesAsync();
    }
    public async Task<MusteriBilgileri?> GetByMusteri(string musteriadi, string musteriTelefon)
    {
        return await
            _musteriler
            .AsNoTracking()
            .FirstOrDefaultAsync(m =>
            m.MusteriAdı == musteriadi &&
            m.MusteriTelefon == musteriTelefon);
    }

    public async Task<bool> Add(GelirDto dto)
    {
        var musteri = await GetByMusteri(dto.MusteriAdı, dto.MusteriTelefon); //burada sorgulama sırasında musteri bilgileri yoksa yeni müşteri ekleniyor. Eğer müşteri bilgileri varsa mevcut müşteri kullanılıyor. AsNoTracking yapıyoruz

        if (musteri is null)
        {
            musteri = new MusteriBilgileri
            {
                MusteriAdı = dto.MusteriAdı,
                MusteriTelefon = dto.MusteriTelefon,
                MusteriAdres = "adres"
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
            Tarih = dto.OlusturmaTarihi
        };

        await _gelirler.AddAsync(gelir);

        await _musteriHakkindas.AddAsync(new MusteriHakkinda
        {
            MusteriId = musteri.MusteriBilgileriId,
            MusteriHakkindaBilgi = dto.MusteriHakkinda
        });

        var sonuc = await _context.SaveChangesAsync();
        return sonuc > 0;
    }


    public async Task<bool> Update(GelirDto dto)
    {
        _musteriler.Update(new MusteriBilgileri
        {
            MusteriBilgileriId = dto.MusteriId,
            MusteriAdı = dto.MusteriAdı,
            MusteriTelefon = dto.MusteriTelefon,
            MusteriAdres = dto.MusteriAdres
        });

        _gelirler.Update(new Gelir
        {
            GelirId = dto.Id,
            Tutar = dto.Tutar,
            AracTürüId = dto.AracTürüId,
            OdemeYöntemiId = dto.OdemeYöntemiId,
            Plaka = dto.Plaka,
            YapılanIslem = dto.YapılanIslem,
            Tarih = dto.OlusturmaTarihi,
            MusteriId = dto.MusteriId
        });

        var sonuc = await _context.SaveChangesAsync();

        return sonuc > 0;

    }


    public async Task<decimal> TumGelir()
    {
        decimal toplamTutar = await _context.Gelirler
         .SumAsync(g => (decimal?)g.Tutar) ?? 0m;
        return toplamTutar;
    }
    public async Task<decimal> NakitGelir()
    {
        decimal NakitTutar = await _context.Gelirler.Where(g => g.OdemeYöntemiId == 2) 
            .SumAsync(g => (decimal?)g.Tutar) ?? 0m;
        return NakitTutar;
    }
    public async Task<decimal> KartGelir()
    {
        decimal KartTutar = await _context.Gelirler.Where(g => g.OdemeYöntemiId == 3)  
            .SumAsync(g => (decimal?)g.Tutar) ?? 0m;
        return KartTutar;
    }
}