using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.VeriErisimi;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<Kitap> Kitaplar { get; set; }
    public DbSet<Yazar> Yazarlar { get; set; }
    public DbSet<KitapYazar> KitapYazarlar { get; set; }
    public DbSet<Kategori> Kategoriler { get; set; }
    public DbSet<Yayinevi> Yayinevleri { get; set; }
    public DbSet<Uye> Uyeler { get; set; }
    public DbSet<Odunc> Oduncler { get; set; }
    public DbSet<Rezervasyon> Rezervasyonlar { get; set; }
    public DbSet<Yorum> Yorumlar { get; set; }
    public DbSet<Ceza> Cezalar { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<KitapYazar>()
            .HasKey(ky => new { ky.KitapId, ky.YazarId });

        modelBuilder.Entity<KitapYazar>()
            .HasOne(ky => ky.Kitap)
            .WithMany(k => k.KitapYazarlar)
            .HasForeignKey(ky => ky.KitapId);

        modelBuilder.Entity<KitapYazar>()
            .HasOne(ky => ky.Yazar)
            .WithMany(y => y.KitapYazarlar)
            .HasForeignKey(ky => ky.YazarId);

        modelBuilder.Entity<Ceza>()
            .Property(c => c.Tutar)
            .HasColumnType("decimal(18,2)");
    }
}