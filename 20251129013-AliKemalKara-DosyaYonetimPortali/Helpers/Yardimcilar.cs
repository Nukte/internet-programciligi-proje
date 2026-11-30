using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using System.Security.Claims;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Helpers
{
    // Birçok yerde kullanılan küçük yardımcı metotlar (extension metotlar).
    // Örn. User.KullaniciId() veya _env.DosyaYolu(...) şeklinde çağrılır.
    public static class Yardimcilar
    {
        // Giriş yapmış kullanıcının Id'sini cookie'deki claim'den okur ve sayıya çevirir
        public static int KullaniciId(this ClaimsPrincipal user)
        {
            string idMetni = user.FindFirstValue(ClaimTypes.NameIdentifier)!;
            return int.Parse(idMetni);
        }

        // Byte sayısını okunur hale getirir (örn. 2048 -> "2 KB")
        public static string Boyut(long byteSayisi)
        {
            string[] birimler = { "B", "KB", "MB", "GB" };
            double deger = byteSayisi;
            int i = 0;

            // 1024'ten büyük olduğu sürece bir üst birime geç (GB'de dur)
            while (deger >= 1024 && i < birimler.Length - 1)
            {
                deger /= 1024;
                i++;
            }
            return $"{deger:0.##} {birimler[i]}";
        }

        // Diskteki dosyanın tam yolunu döndürür.
        // Dosyalar wwwroot dışında tutulur, böylece sadece yetki kontrolünden geçen istekler indirebilir
        public static string DosyaYolu(this IWebHostEnvironment env, string kayitliAd)
        {
            var klasor = Path.Combine(env.ContentRootPath, "Uploads");
            Directory.CreateDirectory(klasor); // klasör yoksa oluşturur, varsa bir şey yapmaz
            return Path.Combine(klasor, kayitliAd);
        }

        // Dosyayı diskten siler (dosya yoksa hata vermez)
        public static void DiskSil(this IWebHostEnvironment env, string kayitliAd)
        {
            var yol = env.DosyaYolu(kayitliAd);
            if (File.Exists(yol))
            {
                File.Delete(yol);
            }
        }

        // Log kaydını ekler; kaydetme işlemi çağıran tarafın SaveAsync'i ile yapılır
        public static Task LogEkle(this IRepository<IslemLog> repo, int? kullaniciId, string islem, string aciklama)
        {
            var log = new IslemLog { KullaniciId = kullaniciId, Islem = islem, Aciklama = aciklama };
            return repo.AddAsync(log);
        }
    }
}
