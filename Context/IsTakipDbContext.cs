using IsTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Context;

public class IsTakipDbContext : DbContext
{
    public DbSet<GelirKategori> GelirKategorileri { get; set; }
    public DbSet<Gelir> Gelirler { get; set; }

    public DbSet<GiderKategori> GiderKategorileri { get; set; }
    public DbSet<Gider> Giderler { get; set; }

    public DbSet<MusteriBilgileri> MusteriBilgileri { get; set; }
    public DbSet<MusteriHakkinda> MusteriHakkindalar { get; set; }
    public DbSet<AracTipi> AracTipleri  { get; set; }
    public DbSet<OdemeTipi> OdemeTipleri  { get; set; }




    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=EMRE-EATZY;Database=IsTakipDb;User Id=sa;Password=190719071907;Encrypt=False; TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Primary Keys
        modelBuilder.Entity<Gelir>()
            .HasKey(g => g.GelirId);

        modelBuilder.Entity<MusteriBilgileri>()
            .HasKey(m => m.MusteriBilgileriId);

        modelBuilder.Entity<MusteriHakkinda>()
            .HasKey(mh => mh.MusteriHakkindaId);


        // MüsteriBilgileri -> Gelir
        // 1 müşteri -> N gelir
        modelBuilder.Entity<Gelir>()
            .HasOne(g => g.Musteri)
            .WithMany(m => m.Gelirler)
            .HasForeignKey(g => g.MusteriId)
            .OnDelete(DeleteBehavior.Restrict);


        // MüsteriBilgileri -> MusteriHakkinda
        // 1 müşteri -> 1 hakkında bilgisi
        modelBuilder.Entity<MusteriHakkinda>()
            .HasOne(mh => mh.Musteri)
            .WithOne(m => m.MusteriHakkinda)
            .HasForeignKey<MusteriHakkinda>(mh => mh.MusteriId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}



