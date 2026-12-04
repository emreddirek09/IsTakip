using IsTakip.Context;
using IsTakip.DTO;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Services;

/// <summary>
/// Gösterge paneli (dashboard) için salt okunur toplamlar.
/// Her metot kendi <see cref="IsTakipDbContext"/>'ini açar ve kapatır.
/// </summary>
public class DashboardService
{
    private static IsTakipDbContext Yeni() => DbContextFactory.Olustur();

    public async Task<decimal> GetTodayTotalGelir()
    {
        DateTime baslangic = DateTime.Today;
        DateTime bitis = DateTime.Today.AddDays(1);

        using var context = Yeni();

        return await context.Gelirler
            .Where(g => g.Tarih >= baslangic && g.Tarih < bitis)
            .Select(g => g.Tutar)
            .ToplamAsync();
    }

    public async Task<int> GetCountofMonth()
    {
        DateTime baslangic = DateTime.Today.AddDays(1);
        DateTime bitis = DateTime.Today.AddDays(-30);

        using var context = Yeni();

        return await context.Gelirler
            .Where(g => g.Tarih >= bitis && g.Tarih <= baslangic)
            .CountAsync();
    }

    public async Task<int> GetCountofWeek()
    {
        DateTime baslangic = DateTime.Today.AddDays(1);
        DateTime bitis = DateTime.Today.AddDays(-7);

        using var context = Yeni();

        return await context.Gelirler
            .Where(g => g.Tarih >= bitis && g.Tarih <= baslangic)
            .CountAsync();
    }

    public async Task<decimal> GetTodayTotalGider()
    {
        DateTime baslangic = DateTime.Today;
        DateTime bitis = DateTime.Today.AddDays(1);

        using var context = Yeni();

        return await context.Giderler
            .Where(g => g.Tarih >= baslangic && g.Tarih <= bitis)
            .Select(g => g.Miktar)
            .ToplamAsync();
    }

    public async Task<List<(DateTime date, int count)>> GetGelirListByDateRange()
    {
        DateTime baslangic = DateTime.Today.AddDays(-6);
        DateTime bitis = DateTime.Today;

        using var context = Yeni();

        var haftalikGelir = await context.Gelirler
            .Where(g => g.Tarih >= baslangic.Date && g.Tarih < bitis.Date.AddDays(1))
            .GroupBy(g => g.Tarih.Date)
            .Select(g => new { Tarih = g.Key, Count = g.Count() })
            .ToListAsync();

        return Enumerable.Range(0, (bitis.Date - baslangic.Date).Days + 1)
            .Select(gun =>
            {
                DateTime tarih = baslangic.Date.AddDays(gun);
                var gelir = haftalikGelir.FirstOrDefault(g => g.Tarih == tarih);
                return (date: tarih, count: gelir?.Count ?? 0);
            })
            .ToList();
    }

    public async Task<List<(DateTime date, int count)>> GetGiderListByDateRange()
    {
        DateTime baslangic = DateTime.Today.AddDays(-6);
        DateTime bitis = DateTime.Today;

        using var context = Yeni();

        var haftalikGider = await context.Giderler
            .Where(g => g.Tarih >= baslangic.Date && g.Tarih < bitis.Date.AddDays(1))
            .GroupBy(g => g.Tarih.Date)
            .Select(g => new { Tarih = g.Key, Count = g.Count() })
            .ToListAsync();

        return Enumerable.Range(0, (bitis.Date - baslangic.Date).Days + 1)
            .Select(gun =>
            {
                DateTime tarih = baslangic.Date.AddDays(gun);
                var gider = haftalikGider.FirstOrDefault(g => g.Tarih == tarih);
                return (date: tarih, count: gider?.Count ?? 0);
            })
            .ToList();
    }

    public async Task<HaftalikFinansOzetiDto> GetHaftalikFinansOzeti()
    {
        DateTime baslangic = DateTime.Today.AddDays(-6);
        DateTime bitis = DateTime.Today.AddDays(1);

        using var context = Yeni();

        decimal toplamGelir = await context.Gelirler
            .Where(x => x.Tarih >= baslangic && x.Tarih < bitis)
            .SumAsync(x => (decimal?)x.Tutar) ?? 0;

        decimal toplamGider = await context.Giderler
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

        using var context = Yeni();

        var gelirler = await context.Gelirler
            .Where(g => g.Tarih >= baslangic && g.Tarih < bitis)
            .GroupBy(g => g.Tarih.Date)
            .Select(g => new { Tarih = g.Key, ToplamGelir = g.Sum(x => x.Tutar) })
            .ToDictionaryAsync(x => x.Tarih, x => x.ToplamGelir);

        var giderler = await context.Giderler
            .Where(g => g.Tarih >= baslangic && g.Tarih < bitis)
            .GroupBy(g => g.Tarih.Date)
            .Select(g => new { Tarih = g.Key, ToplamGider = g.Sum(x => x.Miktar) })
            .ToDictionaryAsync(x => x.Tarih, x => x.ToplamGider);

        return Enumerable.Range(0, 7)
            .Select(gun =>
            {
                DateTime tarih = baslangic.AddDays(gun);
                decimal gelir = gelirler.GetValueOrDefault(tarih, 0m);
                decimal gider = giderler.GetValueOrDefault(tarih, 0m);
                return (date: tarih, netKar: gelir - gider);
            })
            .ToList();
    }
}
