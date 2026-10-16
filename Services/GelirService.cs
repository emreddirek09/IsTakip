using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Repositories;

public class GelirService
{
    private readonly IsTakipDbContext _context;
    private readonly DbSet<MusteriBilgileri> _musteriler;
    private readonly DbSet<Gelir> _gelirler;

    public GelirService()
    {
        _context = new IsTakipDbContext();

        _musteriler = _context.MusteriBilgileri;
        _gelirler = _context.Gelirler;
    }

    public List<Gelir> GetAll()
    {
        return _gelirler.ToList();
    }


    public List<GelirListeDto> GetAllWithDetails()
    {
        return _gelirler
            .AsNoTracking()

            // Müşteri: LEFT JOIN
            .GroupJoin(
                _musteriler.AsNoTracking(),
                gelir => gelir.MusteriId,
                musteri => musteri.Id,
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

            // Araç tipi: LEFT JOIN
            .GroupJoin(
                _context.AracTipleri.AsNoTracking(),
                x => x.Gelir.Id,
                arac => arac.Id,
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

            // Ödeme tipi: LEFT JOIN
            .GroupJoin(
                _context.OdemeTipleri.AsNoTracking(),
                x => x.Gelir.Id,
                odeme => odeme.Id,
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
                    Id = x.Gelir.Id,
                    Tarih = x.Gelir.Tarih,

                    MusteriAdi = x.Musteri != null
                        ? x.Musteri.MusteriAdı
                        : "Müşteri bulunamadı",

                    MusteriTelefon = x.Musteri != null
                        ? x.Musteri.MusteriTelefon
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
            .ToList();
    }

    public void Delete(int id)
    {
        var gelir = _gelirler.FirstOrDefault(g => g.Id == id);

        if (gelir == null)
            return;

        _gelirler.Remove(gelir);
        _context.SaveChanges();
    } 
    public async Task<MusteriBilgileri?> GetByMusteri(string musteriadi,string musteriTelefon)
    {
        return await _musteriler.FirstOrDefaultAsync(m =>
            m.MusteriAdı == musteriadi &&
            m.MusteriTelefon == musteriTelefon);
    }

    public async Task<bool> Add(GelirDto dto)
    {
        try
        {
            var musteri = await GetByMusteri(dto.MusteriAdı, dto.MusteriTelefon);

            if (musteri is null)
            {
                musteri = new MusteriBilgileri
                {
                    MusteriAdı = dto.MusteriAdı,
                    MusteriTelefon = dto.MusteriTelefon,
                    MusteriAdres = "adres"
                };

                await _musteriler.AddAsync(musteri); 
            }

            var gelir = new Gelir
            {
                Tutar = dto.Tutar,
                AracTürü = dto.AracTürü,
                MusteriId = musteri.Id,
                OdemeYöntemi = dto.OdemeYöntemi,
                Plaka = dto.Plaka,
                YapılanIslem = dto.YapılanIslem,
                Tarih = dto.OlusturmaTarihi
            };

            await _gelirler.AddAsync(gelir);

            var sonuc = await _context.SaveChangesAsync();

            return sonuc > 0;
        }
        catch (Exception ex)
        {

            throw;
        }       
           

    }


    public async Task<bool> Update(GelirDto dto)
    {
        try
        {  
             
            _musteriler.Update(new MusteriBilgileri
            {
                Id = dto.Id,
                MusteriAdı = dto.MusteriAdı,
                MusteriTelefon = dto.MusteriTelefon,
                MusteriAdres = dto.MusteriAdres 
            });
             

            _gelirler.Update(new Gelir
            {
                Id = dto.Id,
                Tutar = dto.Tutar,
                AracTürü = dto.AracTürü,
                MusteriId = dto.MusteriId,
                OdemeYöntemi = dto.OdemeYöntemi,
                Plaka = dto.Plaka,
                YapılanIslem = dto.YapılanIslem,
                Tarih = dto.OlusturmaTarihi
            });
             
            var sonuc = await _context.SaveChangesAsync();

            return sonuc > 0;
        }
        catch (Exception ex)
        {

            throw;
        }
        
    }


    public void Delete(GelirDto dto)
    {
        throw new NotImplementedException();
    }
}