using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Data
{
    public static class DbSeeder
    {
        // Uygulama açılırken bekleyen migration'ları uygular ve varsayılan kullanıcıları ekler
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.MigrateAsync();

            if (await db.Kullanicilar.AnyAsync()) return;

            var hasher = new PasswordHasher<Kullanici>();
            var admin = new Kullanici { AdSoyad = "Sistem Yöneticisi", Email = "admin@portal.com", Rol = Roller.Admin, KotaMB = 5000 };
            admin.SifreHash = hasher.HashPassword(admin, "Admin123!");
            var uye = new Kullanici { AdSoyad = "Demo Kullanıcı", Email = "demo@portal.com", Rol = Roller.Uye };
            uye.SifreHash = hasher.HashPassword(uye, "Demo123!");

            db.Kullanicilar.AddRange(admin, uye);
            db.Klasorler.AddRange(
                new Klasor { Ad = "Belgeler", Kullanici = uye },
                new Klasor { Ad = "Resimler", Kullanici = uye });
            db.IslemLoglari.Add(new IslemLog { Islem = "Sistem", Aciklama = "Varsayılan kullanıcılar oluşturuldu." });
            await db.SaveChangesAsync();
        }
    }
}
