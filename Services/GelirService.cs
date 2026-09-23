

using IsTakip.Context;
using IsTakip.DTO; 
using Microsoft.EntityFrameworkCore;
using IsTakip.Entities;

namespace IsTakip.Repositories;

internal class GelirService
{
    IsTakipDbContext _context = new();
    DbSet<Gelir> _gelirler;
    public GelirService()
    {
        _gelirler = _context.Gelirler;
    }
    public List<Gelir> GetAll()
    {
       return _gelirler.ToList();         
    }

    public Gelir GetById(int id)
    {
        return _gelirler.FirstOrDefault(g => g.Id == id);
    }

    public async Task<EntityState> Add(GelirDto dto)
    {
        _gelirler.Add(new Gelir
        {
            Id = dto.Id,
            Tutar = dto.Tutar,
            AracTürü = dto.AracTürü,
            MusteriAdı = dto.MusteriAdı,
            MusteriHakkinda = dto.MusteriHakkinda,   
            OdemeYöntemi = dto.OdemeYöntemi,
            Plaka = dto.Plaka,
            YapılanIslem = dto.YapılanIslem,
            Tarih = dto.OlusturmaTarihi

        });
        await _context.SaveChangesAsync();

        return _context.Entry(dto).State;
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
