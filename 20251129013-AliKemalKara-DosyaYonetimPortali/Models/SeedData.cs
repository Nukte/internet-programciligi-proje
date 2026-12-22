using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FilePortal.Models
{
    // Uygulama açılırken çalışır: migration'ları uygular, roller ve ilk kullanıcılar yoksa ekler.
    public static class SeedData
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();

            await context.Database.MigrateAsync();

            // 1) Roller
            foreach (var roleName in new[] { "Admin", "Uye" })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new AppRole { Name = roleName });
                }
            }

            // 2) Kullanıcılar daha önce eklendiyse çık
            if (await userManager.Users.AnyAsync())
            {
                return;
            }

            var admin = new AppUser
            {
                UserName = "admin",
                Email = "admin@portal.com",
                FullName = "Sistem Yöneticisi",
                PhotoUrl = "no-img.png",
                QuotaMB = 5000,
                IsActive = true,
                Created = DateTime.Now
            };
            await userManager.CreateAsync(admin, "Admin123!");
            await userManager.AddToRoleAsync(admin, "Admin");

            var demo = new AppUser
            {
                UserName = "demo",
                Email = "demo@portal.com",
                FullName = "Demo Kullanıcı",
                PhotoUrl = "no-img.png",
                QuotaMB = 500,
                IsActive = true,
                Created = DateTime.Now
            };
            await userManager.CreateAsync(demo, "Demo123!");
            await userManager.AddToRoleAsync(demo, "Uye");

            // 3) Demo kullanıcıya örnek klasörler
            context.Folders.Add(new Folder { Name = "Belgeler", UserId = demo.Id, IsActive = true, Created = DateTime.Now, Updated = DateTime.Now });
            context.Folders.Add(new Folder { Name = "Resimler", UserId = demo.Id, IsActive = true, Created = DateTime.Now, Updated = DateTime.Now });
            context.ActivityLogs.Add(new ActivityLog { Action = "Sistem", Description = "Varsayılan roller ve kullanıcılar oluşturuldu.", IsActive = true, Created = DateTime.Now, Updated = DateTime.Now });
            await context.SaveChangesAsync();
        }
    }
}
