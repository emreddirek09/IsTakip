

using IsTakip.Context;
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
        DateTime baslangic = DateTime.Today;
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

    //public async Task<List<(DateTime date, decimal total)>> GetGelirListByDateRange()
    //{
    //    DateTime baslangic = DateTime.Today.AddDays(-6);
    //    DateTime bitis = DateTime.Today;

    //    var haftalikGelir = await _gelirs
    //        .Where(g => g.Tarih >= baslangic.Date &&
    //                    g.Tarih < bitis.Date.AddDays(1))
    //        .GroupBy(g => g.Tarih.Date)
    //        .Select(g => new
    //        {
    //            Tarih = g.Key,
    //            Toplam = g.Sum(x => x.Tutar)
    //        })
    //        .ToListAsync();

    //    return Enumerable.Range(0, 7)
    //        .Select(gun =>
    //        {
    //            DateTime tarih = baslangic.Date.AddDays(gun);
    //            var gelir = haftalikGelir.FirstOrDefault(g => g.Tarih == tarih);

    //            return (
    //                date: tarih,
    //                total: gelir?.Toplam ?? 0m
    //            );
    //        })
    //        .ToList();
    //}
    //public async Task<List<(DateTime date, decimal total)>> GetGiderListByDateRange()
    //{
    //    DateTime baslangic = DateTime.Today.AddDays(-6);
    //    DateTime bitis = DateTime.Today;

    //    var haftalikGider = await _giders
    //        .Where(g => g.Tarih >= baslangic.Date &&
    //                    g.Tarih < bitis.Date.AddDays(1))
    //        .GroupBy(g => g.Tarih.Date)
    //        .Select(g => new
    //        {
    //            Tarih = g.Key,
    //            Toplam = g.Sum(x => x.Miktar)
    //        })
    //        .ToListAsync();

    //    return Enumerable.Range(0, 7)
    //        .Select(gun =>
    //        {
    //            DateTime tarih = baslangic.Date.AddDays(gun);
    //            var gider = haftalikGider.FirstOrDefault(g => g.Tarih == tarih);

    //            return (
    //                date: tarih,
    //                total: gider?.Toplam ?? 0m
    //            );
    //        })
    //        .ToList();
    //}
}
