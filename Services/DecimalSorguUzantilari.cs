using IsTakip.Context;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Services;

/// <summary>
/// <c>decimal</c> toplamları için sağlayıcıdan bağımsız yardımcı.
///
/// Neden gerekli?
/// SQLite, <c>decimal</c> alanlarını metin olarak saklar ve sunucu tarafında
/// SUM uygulanamaz ("SQLite cannot apply aggregate operator 'Sum' on
/// expressions of type 'decimal'"). SQL Server'da ise mevcut sunucu tarafı
/// toplam korunur; davranış değişmez.
/// </summary>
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
