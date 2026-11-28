using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
        public DbSet<Klasor> Klasorler => Set<Klasor>();
        public DbSet<Dosya> Dosyalar => Set<Dosya>();
        public DbSet<Paylasim> Paylasimlar => Set<Paylasim>();
        public DbSet<IslemLog> IslemLoglari => Set<IslemLog>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Kullanici>().HasIndex(k => k.Email).IsUnique();
            mb.Entity<Paylasim>().HasIndex(p => p.Token).IsUnique();

            // SQL Server birden fazla cascade yolunu kabul etmediği için klasör ilişkileri NoAction
            mb.Entity<Klasor>()
                .HasOne(k => k.UstKlasor).WithMany(k => k.AltKlasorler)
                .HasForeignKey(k => k.UstKlasorId).OnDelete(DeleteBehavior.NoAction);

            mb.Entity<Dosya>()
                .HasOne(d => d.Klasor).WithMany(k => k.Dosyalar)
                .HasForeignKey(d => d.KlasorId).OnDelete(DeleteBehavior.NoAction);

            mb.Entity<IslemLog>()
                .HasOne(l => l.Kullanici).WithMany()
                .HasForeignKey(l => l.KullaniciId).OnDelete(DeleteBehavior.SetNull);
        }
    }
}
