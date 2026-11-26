namespace IsTakip.Context;

 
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
