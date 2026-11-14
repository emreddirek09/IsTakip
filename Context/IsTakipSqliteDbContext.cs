using Microsoft.EntityFrameworkCore;

namespace IsTakip.Context;
 
public class IsTakipSqliteDbContext : IsTakipDbContext
{
    public IsTakipSqliteDbContext()
    {
    }

    public IsTakipSqliteDbContext(DbContextOptions<IsTakipSqliteDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
        {
            return;
        }

        optionsBuilder.UseSqlite(DbConfiguration.GetSqliteConnectionString());
    }
}
