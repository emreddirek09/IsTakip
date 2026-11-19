using IsTakip.Context;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Services;
 
public static class DecimalSorguUzantilari
{
    public static async Task<decimal> ToplamAsync(
        this IQueryable<decimal> sorgu,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sorgu);

        if (!VeritabaniAyarlari.SqliteMi)
        {
            return await sorgu.SumAsync(cancellationToken);
        }

        // SQLite: toplam istemci tarafında, decimal hassasiyeti korunarak hesaplanır.
        List<decimal> degerler = await sorgu.ToListAsync(cancellationToken);
        return degerler.Sum();
    }
}
