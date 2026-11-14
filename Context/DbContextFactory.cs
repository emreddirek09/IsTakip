namespace IsTakip.Context;

/// <summary>
/// Servislerin DbContext üretirken kullandığı tek nokta.
/// Aktif sağlayıcıya göre doğru context'i döndürür; böylece servisler
/// hangi veritabanına bağlandıklarını bilmek zorunda kalmaz.
/// </summary>
public static class DbContextFactory
{
    public static IsTakipDbContext Olustur()
    {
        DbConfiguration.Baslat();

        return VeritabaniAyarlari.SqliteMi
            ? new IsTakipSqliteDbContext()
            : new IsTakipDbContext();
    }
}
