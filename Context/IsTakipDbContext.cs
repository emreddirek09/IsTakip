using IsTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Context;

public class IsTakipDbContext : DbContext
{
    public DbSet<Gelir> Gelirler { get; set; }
    public DbSet<GiderKategori> GiderKategorileri { get; set; }
    public DbSet<GelirKategori> GelirKategorileri { get; set; }
    public DbSet<Gider> Giderler { get; set; }
    public DbSet<MusteriBilgileri> MusteriBilgileri { get; set; }
    public DbSet<MusteriHakkinda> MusteriHakkindalar { get; set; }
    public DbSet<GelirTuru> GelirTurleri { get; set; }
    public DbSet<OdemeTipi> OdemeTipleri { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Lisans> Lisanslar { get; set; }
    public DbSet<Ceviri> Ceviriler { get; set; }
    public DbSet<Dil> Diller { get; set; }



    public IsTakipDbContext()
    {
    }

    public IsTakipDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
        {
            return;
        } 
        DbConfiguration.Baslat();

        if (VeritabaniAyarlari.SqliteMi)
        {
            optionsBuilder.UseSqlite(DbConfiguration.GetSqliteConnectionString());
        }
        else
        {
            optionsBuilder.UseSqlServer(DbConfiguration.GetConnectionString());
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserRole>()
            .HasKey(ur => new { ur.UserId, ur.RoleId });

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId);

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.UserName)
            .IsUnique();

        modelBuilder.Entity<Role>()
            .HasIndex(r => r.RoleName)
            .IsUnique();

        modelBuilder.Entity<OdemeTipi>()
            .HasIndex(o => o.OdemeTipiId)
            .IsUnique();
         
        modelBuilder.Entity<Ceviri>()
            .HasKey(c => new { c.Anahtar, c.DilKodu });

        modelBuilder.Entity<Ceviri>()
            .Property(c => c.Anahtar)
            .HasMaxLength(400);

        modelBuilder.Entity<Ceviri>()
            .Property(c => c.DilKodu)
            .HasMaxLength(10);

        modelBuilder.Entity<Ceviri>()
            .Property(c => c.Metin)
            .HasMaxLength(400);

        modelBuilder.Entity<Dil>()
            .HasKey(d => d.Kod);

        modelBuilder.Entity<Dil>()
            .Property(d => d.Kod)
            .HasMaxLength(10);

        modelBuilder.Entity<Dil>()
            .Property(d => d.Ad)
            .HasMaxLength(60);

        // Primary Keys
        modelBuilder.Entity<Gelir>()
            .HasKey(g => g.GelirId);

        modelBuilder.Entity<MusteriBilgileri>()
            .HasKey(m => m.MusteriBilgileriId);

        modelBuilder.Entity<MusteriHakkinda>()
            .HasKey(mh => mh.MusteriHakkindaId);


        modelBuilder.Entity<Gelir>()
            .HasOne(g => g.Musteri)
            .WithMany(m => m.Gelirler)
            .HasForeignKey(g => g.MusteriId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Gelir>()
            .HasOne(g => g.User)
            .WithMany(u => u.Gelirler)
            .HasForeignKey(g => g.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Gider>()
            .HasOne(g => g.User)
            .WithMany(u => u.Giderler)
            .HasForeignKey(g => g.UserId)
            .OnDelete(DeleteBehavior.Restrict);


        modelBuilder.Entity<MusteriHakkinda>()
            .HasOne(mh => mh.Musteri)
            .WithMany(m => m.MusteriHakkindalar)
            .HasForeignKey(mh => mh.MusteriId)
            .OnDelete(DeleteBehavior.Cascade);


    }



}