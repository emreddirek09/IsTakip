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

    public async Task<Gelir?> GetById(int id)
    {
        return await _gelirler
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<MusteriBilgileri?> GetByMusteri(
        string musteriadi,
        long musteriTelefon)
    {
        return await _musteriler.FirstOrDefaultAsync(m =>
            m.MusteriAdı == musteriadi ||
            m.MusteriTelefon == musteriTelefon);
    }

    public async Task<bool> Add(GelirDto dto)
    {
        var musteri = new MusteriBilgileri
        {
            MusteriAdı = dto.MusteriAdı,
            MusteriTelefon = dto.MusteriTelefon,
            MusteriAdres = "adres"
        };

        await _musteriler.AddAsync(musteri);

        await _context.SaveChangesAsync();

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

    public void Update(GelirDto dto)
    {
        throw new NotImplementedException();
    }

    public void Delete(GelirDto dto)
    {
        throw new NotImplementedException();
    }
}