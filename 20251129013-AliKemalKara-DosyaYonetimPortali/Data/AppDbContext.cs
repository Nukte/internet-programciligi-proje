using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Data
{
    // Veritabanı bağlantısı: hangi tabloların olduğunu ve tablolar arası ilişkileri EF Core'a anlatır.
    public class AppDbContext : DbContext
    {
        // Bağlantı ayarları (connection string) Program.cs'den gelir
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Veritabanındaki tablolar
        public DbSet<Kullanici> Kullanicilar
        {
            get { return Set<Kullanici>(); }
        }

        public DbSet<Klasor> Klasorler
        {
            get { return Set<Klasor>(); }
        }

        public DbSet<Dosya> Dosyalar
        {
            get { return Set<Dosya>(); }
        }

        public DbSet<Paylasim> Paylasimlar
        {
            get { return Set<Paylasim>(); }
        }

        public DbSet<IslemLog> IslemLoglari
        {
            get { return Set<IslemLog>(); }
        }

        // Tablo kuralları: benzersiz alanlar ve ilişkilerde silme davranışı
        protected override void OnModelCreating(ModelBuilder mb)
        {
            // Aynı e-posta ile iki kullanıcı, aynı token ile iki paylaşım olamaz
            mb.Entity<Kullanici>().HasIndex(k => k.Email).IsUnique();
            mb.Entity<Paylasim>().HasIndex(p => p.Token).IsUnique();

            // SQL Server birden fazla cascade yolunu kabul etmediği için klasör ilişkileri NoAction
            mb.Entity<Klasor>()
                .HasOne(k => k.UstKlasor).WithMany(k => k.AltKlasorler)
                .HasForeignKey(k => k.UstKlasorId).OnDelete(DeleteBehavior.NoAction);

            mb.Entity<Dosya>()
                .HasOne(d => d.Klasor).WithMany(k => k.Dosyalar)
                .HasForeignKey(d => d.KlasorId).OnDelete(DeleteBehavior.NoAction);

            // Kullanıcı silinirse log kayıtları kalır, sadece KullaniciId boşaltılır
            mb.Entity<IslemLog>()
                .HasOne(l => l.Kullanici).WithMany()
                .HasForeignKey(l => l.KullaniciId).OnDelete(DeleteBehavior.SetNull);
        }
    }
}
