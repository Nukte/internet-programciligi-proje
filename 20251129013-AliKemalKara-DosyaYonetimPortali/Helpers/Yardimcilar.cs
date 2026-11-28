using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using System.Security.Claims;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Helpers
{
    public static class Yardimcilar
    {
        public static int KullaniciId(this ClaimsPrincipal user)
            => int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public static string Boyut(long byteSayisi)
        {
            string[] birimler = { "B", "KB", "MB", "GB" };
            double deger = byteSayisi;
            int i = 0;
            while (deger >= 1024 && i < birimler.Length - 1) { deger /= 1024; i++; }
            return $"{deger:0.##} {birimler[i]}";
        }

        // Log kaydını ekler; kaydetme işlemi çağıran tarafın SaveAsync'i ile yapılır
        public static Task LogEkle(this IRepository<IslemLog> repo, int? kullaniciId, string islem, string aciklama)
            => repo.AddAsync(new IslemLog { KullaniciId = kullaniciId, Islem = islem, Aciklama = aciklama });
    }
}
