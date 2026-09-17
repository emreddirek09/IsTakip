using Microsoft.EntityFrameworkCore; 

namespace IsTakip.Context
{
    public class IsTakipDbContext:DbContext
    {
        public DbSet<GelirKategori> GelirKategorileri { get; set; }
        public DbSet<Gelir> Gelirler { get; set; }
        public DbSet<GiderKategori> GiderKategorileri { get; set; }
        public DbSet<Gider> Giderler { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=EMRE-EATZY;Database=IsTakipDb;User Id=sa;Password=190719071907;Encrypt=False; TrustServerCertificate=True;");
        }

    }

    public class GelirKategori
    {
        public int Id { get; set; }

        public string Ad { get; set; } = string.Empty;
    }

    public class Gelir
    {
        public int Id { get; set; }

        public string Ad { get; set; } = string.Empty;

        public decimal Miktar { get; set; }

        public DateTime Tarih { get; set; }

        public int GelirKategoriId { get; set; }

        public GelirKategori GelirKategori { get; set; } = null!;
    }

    public class GiderKategori
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
    }

    public class Gider
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public decimal Miktar { get; set; }
        public DateTime Tarih { get; set; }
        public int GiderKategoriId { get; set; }
        public GiderKategori GiderKategori { get; set; } = null!;
    }
}
