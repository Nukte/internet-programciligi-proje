using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FilePortal.Models
{
    // IdentityDbContext, Identity tablolarını (AspNetUsers, AspNetRoles, AspNetUserRoles ...) kendisi ekler.
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public DbSet<Folder> Folders { get; set; }
        public DbSet<FileItem> Files { get; set; }
        public DbSet<Share> Shares { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity tablolarının ayarları için önce base çağrılmalı
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Share>().HasIndex(s => s.Token).IsUnique();

            // SQL Server aynı tabloya giden birden fazla cascade yoluna izin vermediği için
            // klasör-klasör ve klasör-dosya ilişkilerinde otomatik silme kapalı
            modelBuilder.Entity<Folder>()
                .HasOne(f => f.ParentFolder)
                .WithMany(f => f.SubFolders)
                .HasForeignKey(f => f.ParentFolderId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<FileItem>()
                .HasOne(f => f.Folder)
                .WithMany(f => f.Files)
                .HasForeignKey(f => f.FolderId)
                .OnDelete(DeleteBehavior.NoAction);

            // Kullanıcı silinince işlem geçmişi silinmesin, UserId boş kalsın
            modelBuilder.Entity<ActivityLog>()
                .HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
