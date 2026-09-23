using IsTakip.Entities;
using Microsoft.EntityFrameworkCore; 

namespace IsTakip.Context;

public class IsTakipDbContext:DbContext
{
    public DbSet<GelirKategori> GelirKategorileri { get; set; } // repository pattern için DbSet ekledim
    public DbSet<Gelir> Gelirler { get; set; }
    public DbSet<GiderKategori> GiderKategorileri { get; set; }
    public DbSet<Gider> Giderler { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=EMRE-EATZY;Database=IsTakipDb;User Id=sa;Password=190719071907;Encrypt=False; TrustServerCertificate=True;");
    }

}



