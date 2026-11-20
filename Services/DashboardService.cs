

using IsTakip.Context;
using IsTakip.DTO;
using IsTakip.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Graph.Models;

namespace IsTakip.Services;

public class DashboardService
{
    private readonly IsTakipDbContext _context;
    private readonly DbSet<Gelir> _gelirs;
    private readonly DbSet<Gider> _giders;


    public DashboardService()
    {
        _context = DbContextFactory.Olustur();

        _gelirs = _context.Gelirler;
        _giders = _context.Giderler;
    }

    public async Task<decimal> GetTodayTotalGelir()
    {
        DateTime baslangic = DateTime.Today;
        DateTime bitis = DateTime.Today.AddDays(1);

        return await _gelirs
            .Where(g => g.Tarih >= baslangic && g.Tarih <= bitis)
            .Select(g => g.Tutar)
            .ToplamAsync();
    }

    public async Task<int> GetCountofMonth()
    {
        DateTime baslangic = DateTime.Today.AddDays(1);
        DateTime bitis = DateTime.Today.AddDays(-30);
        return await _gelirs
            .Where(g => g.Tarih >= bitis && g.Tarih <= baslangic)
            .CountAsync();
    }
    public async Task<int> GetCountofWeek()
    {
        DateTime baslangic = DateTime.Today.AddDays(1);
        DateTime bitis = DateTime.Today.AddDays(-7);
        return await _gelirs
           .Where(g => g.Tarih >= bitis && g.Tarih <= baslangic)
            .CountAsync();
    }

    public async Task<decimal> GetTodayTotalGider()
    {
        DateTime baslangic = DateTime.Today;
        DateTime bitis = DateTime.Today.AddDays(1);

        return await _giders
            .Where(g => g.Tarih >= baslangic && g.Tarih <= bitis)
            .Select(g => g.Miktar)
            .ToplamAsync();
    }

    public async Task<List<(DateTime date, int count)>> GetGelirListByDateRange()
    {
        DateTime baslangic = DateTime.Today.AddDays(-6);
        DateTime bitis = DateTime.Today;

        var haftalikGelir = await _gelirs
            .Where(g => g.Tarih >= baslangic.Date &&
                        g.Tarih < bitis.Date.AddDays(1))
            .GroupBy(g => g.Tarih.Date)
            .Select(g => new
            {
                Tarih = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        var sonuc = Enumerable.Range(0, (bitis.Date - baslangic.Date).Days + 1)
            .Select(gun =>
            {
                DateTime tarih = baslangic.Date.AddDays(gun);

                var gelir = haftalikGelir
                    .FirstOrDefault(g => g.Tarih == tarih);

                return (
                    date: tarih,
                    count: gelir?.Count ?? 0
                );
            })
            .ToList();

        return sonuc;
    }

    public async Task<List<(DateTime date, int count)>> GetGiderListByDateRange()
    {
        DateTime baslangic = DateTime.Today.AddDays(-6);
        DateTime bitis = DateTime.Today;

        var haftalikGider = await _giders
            .Where(g => g.Tarih >= baslangic.Date &&
                        g.Tarih < bitis.Date.AddDays(1))
            .GroupBy(g => g.Tarih.Date)
            .Select(g => new
            {
                Tarih = g.Key,
                Count = g.Count()

            })
            .ToListAsync();

        var sonuc = Enumerable.Range(0, (bitis.Date - baslangic.Date).Days + 1)
            .Select(gun =>
            {
                DateTime tarih = baslangic.Date.AddDays(gun);

                var gider = haftalikGider
                    .FirstOrDefault(g => g.Tarih == tarih);

                return (
                    date: tarih,
                    count: gider?.Count ?? 0
                );
            })
            .ToList();

        return sonuc;
    }
    public async Task<HaftalikFinansOzetiDto> GetHaftalikFinansOzeti()
    {
        DateTime baslangic = DateTime.Today.AddDays(-6);
        DateTime bitis = DateTime.Today.AddDays(1);

        decimal toplamGelir = await _gelirs
            .Where(x => x.Tarih >= baslangic && x.Tarih < bitis)
            .SumAsync(x => (decimal?)x.Tutar) ?? 0;

        decimal toplamGider = await _giders
            .Where(x => x.Tarih >= baslangic && x.Tarih < bitis)
            .SumAsync(x => (decimal?)x.Miktar) ?? 0;

        return new HaftalikFinansOzetiDto
        {
            ToplamGelir = toplamGelir,
            ToplamGider = toplamGider
        };
    }
    public async Task<List<(DateTime date, decimal netKar)>> GetWeeklyNetKarList()
    {
        DateTime baslangic = DateTime.Today.AddDays(-6);
        DateTime bitis = DateTime.Today.AddDays(1);

        // Günlük toplam gelirler
        var gelirler = await _gelirs
            .Where(g => g.Tarih >= baslangic && g.Tarih < bitis)
            .GroupBy(g => g.Tarih.Date)
            .Select(g => new
            {
                Tarih = g.Key,
                ToplamGelir = g.Sum(x => x.Tutar)
            })
            .ToDictionaryAsync(x => x.Tarih, x => x.ToplamGelir);

        // Günlük toplam giderler
        var giderler = await _giders
            .Where(g => g.Tarih >= baslangic && g.Tarih < bitis)
            .GroupBy(g => g.Tarih.Date)
            .Select(g => new
            {
                Tarih = g.Key,
                ToplamGider = g.Sum(x => x.Miktar)
            })
            .ToDictionaryAsync(x => x.Tarih, x => x.ToplamGider);

        var sonuc = Enumerable.Range(0, 7)
            .Select(gun =>
            {
                DateTime tarih = baslangic.AddDays(gun);

                decimal gelir = gelirler.GetValueOrDefault(tarih, 0m);
                decimal gider = giderler.GetValueOrDefault(tarih, 0m);

                return (
                    date: tarih,
                    netKar: gelir - gider
                );
            })
            .ToList();

        return sonuc;
    }



}
