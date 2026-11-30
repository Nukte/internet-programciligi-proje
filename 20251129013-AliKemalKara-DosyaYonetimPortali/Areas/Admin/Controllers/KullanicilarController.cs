using _20251129013_AliKemalKara_DosyaYonetimPortali.Helpers;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Areas.Admin.Controllers
{
    // Yönetici paneli > Kullanıcılar sayfası.
    // Listeleme/arama, ekleme, düzenleme ve AJAX ile aktif/pasif yapma ve silme işlemleri.
    // AdminBaseController'dan türediği için sadece Admin rolü erişebilir.
    public class KullanicilarController : AdminBaseController
    {
        private readonly IRepository<Kullanici> _kullanicilar;
        private readonly IRepository<Dosya> _dosyalar;
        private readonly IRepository<IslemLog> _loglar;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;

        // Şifreleri hash'lemek için
        private readonly PasswordHasher<Kullanici> _hasher = new();

        public KullanicilarController(IRepository<Kullanici> kullanicilar, IRepository<Dosya> dosyalar,
            IRepository<IslemLog> loglar, IWebHostEnvironment env, IMapper mapper)
        {
            _kullanicilar = kullanicilar;
            _dosyalar = dosyalar;
            _loglar = loglar;
            _env = env;
            _mapper = mapper;
        }

        // GET /Admin/Kullanicilar?q=... : kullanıcı listesi. q doluysa ada veya e-postaya göre arar.
        public async Task<IActionResult> Index(string? q)
        {
            // 1) Kullanıcıları dosyalarıyla birlikte getir (kota kullanımını hesaplamak için)
            List<Kullanici> liste;
            if (string.IsNullOrWhiteSpace(q))
            {
                liste = await _kullanicilar.GetAllAsync(null, k => k.Dosyalar);
            }
            else
            {
                liste = await _kullanicilar.GetAllAsync(k => k.AdSoyad.Contains(q) || k.Email.Contains(q), k => k.Dosyalar);
            }

            // 2) Her kullanıcı için ekranda gösterilecek satırı hazırla (dosya sayısı ve kullandığı alan)
            var satirlar = new List<KullaniciListeVM>();
            foreach (var kullanici in liste.OrderBy(k => k.AdSoyad))
            {
                var satir = new KullaniciListeVM();
                satir.Kullanici = kullanici;
                satir.DosyaSayisi = kullanici.Dosyalar.Count(d => !d.SilindiMi);
                satir.KullanilanByte = kullanici.Dosyalar.Sum(d => d.BoyutByte);
                satirlar.Add(satir);
            }

            ViewBag.Q = q;
            return View(satirlar);
        }

        // GET /Admin/Kullanicilar/Ekle : boş kullanıcı formu. Ekle ve Düzenle aynı "Form" view'ını kullanır.
        [HttpGet]
        public IActionResult Ekle()
        {
            return View("Form", new KullaniciFormVM());
        }

        // POST /Admin/Kullanicilar/Ekle : yeni kullanıcıyı kaydeder.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(KullaniciFormVM vm)
        {
            // 1) Yeni kullanıcıda şifre zorunlu (düzenlemede boş bırakılabilir, o yüzden ViewModel'de [Required] yok)
            if (string.IsNullOrWhiteSpace(vm.Sifre))
            {
                ModelState.AddModelError(nameof(vm.Sifre), "Yeni kullanıcı için şifre zorunludur.");
            }

            // 2) E-posta başka bir kullanıcıda var mı?
            await EmailKontrol(vm);

            if (!ModelState.IsValid)
            {
                return View("Form", vm);
            }

            // 3) AutoMapper: formdaki alanları yeni bir Kullanici nesnesine kopyalar
            var kullanici = _mapper.Map<Kullanici>(vm);
            AlanlariDuzenle(kullanici);

            // 4) Şifreyi hash'le
            kullanici.SifreHash = _hasher.HashPassword(kullanici, vm.Sifre!);

            // 5) Ekle + log, tek SaveAsync ile kaydet
            await _kullanicilar.AddAsync(kullanici);
            await _loglar.LogEkle(User.KullaniciId(), "Kullanıcı Ekleme", $"{kullanici.Email} kullanıcısı eklendi.");
            await _kullanicilar.SaveAsync();

            TempData["Mesaj"] = "Kullanıcı eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Admin/Kullanicilar/Duzenle/5 : kullanıcının bilgileriyle dolu formu gösterir.
        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var kullanici = await _kullanicilar.GetByIdAsync(id);
            if (kullanici == null)
            {
                return NotFound();
            }

            // AutoMapper: Kullanici -> KullaniciFormVM (şifre alanı boş kalır)
            var vm = _mapper.Map<KullaniciFormVM>(kullanici);
            return View("Form", vm);
        }

        // POST /Admin/Kullanicilar/Duzenle : değişiklikleri kaydeder.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(KullaniciFormVM vm)
        {
            var kullanici = await _kullanicilar.GetByIdAsync(vm.Id);
            if (kullanici == null)
            {
                return NotFound();
            }

            await EmailKontrol(vm);

            // Admin kendi rolünü düşürüp veya kendini pasif yapıp panelden kilitlenmesin
            bool kendisiMi = kullanici.Id == User.KullaniciId();
            bool yetkisiniDusuruyor = vm.Rol != Roller.Admin || !vm.AktifMi;
            if (kendisiMi && yetkisiniDusuruyor)
            {
                ModelState.AddModelError("", "Kendi yönetici yetkinizi veya hesabınızı pasif yapamazsınız.");
            }

            if (!ModelState.IsValid)
            {
                return View("Form", vm);
            }

            // AutoMapper: formdaki değerleri MEVCUT kullanıcının üstüne yazar
            // (Id, şifre hash'i, kayıt tarihi MapProfile'da Ignore edildiği için değişmez)
            _mapper.Map(vm, kullanici);
            AlanlariDuzenle(kullanici);

            // Şifre alanı boş bırakıldıysa eski şifre aynen kalır
            if (!string.IsNullOrWhiteSpace(vm.Sifre))
            {
                kullanici.SifreHash = _hasher.HashPassword(kullanici, vm.Sifre);
            }

            _kullanicilar.Update(kullanici);
            await _loglar.LogEkle(User.KullaniciId(), "Kullanıcı Güncelleme", $"{kullanici.Email} kullanıcısı güncellendi.");
            await _kullanicilar.SaveAsync();

            TempData["Mesaj"] = "Kullanıcı güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // AJAX: POST /Admin/Kullanicilar/DurumDegistir/5
        // Kullanıcıyı aktifse pasif, pasifse aktif yapar. Sayfa yenilenmez, JSON cevap döner.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumDegistir(int id)
        {
            var kullanici = await _kullanicilar.GetByIdAsync(id);
            if (kullanici == null)
            {
                return Json(new { basarili = false, mesaj = "Kullanıcı bulunamadı." });
            }

            if (kullanici.Id == User.KullaniciId())
            {
                return Json(new { basarili = false, mesaj = "Kendi hesabınızı pasif yapamazsınız." });
            }

            // Durumu tersine çevir
            kullanici.AktifMi = !kullanici.AktifMi;

            string durumYazisi;
            if (kullanici.AktifMi)
            {
                durumYazisi = "aktif";
            }
            else
            {
                durumYazisi = "pasif";
            }

            _kullanicilar.Update(kullanici);
            await _loglar.LogEkle(User.KullaniciId(), "Kullanıcı Durumu", $"{kullanici.Email} {durumYazisi} yapıldı.");
            await _kullanicilar.SaveAsync();

            // JavaScript bu cevaba bakıp butonun rengini ve yazısını değiştirir
            return Json(new { basarili = true, aktifMi = kullanici.AktifMi, mesaj = $"{kullanici.AdSoyad} {durumYazisi} yapıldı." });
        }

        // AJAX: POST /Admin/Kullanicilar/Sil/5
        // Kullanıcıyı siler. Dosyaları, klasörleri ve paylaşımları veritabanında cascade ile silinir;
        // diskteki dosyaları da biz siliyoruz.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var kullanici = await _kullanicilar.GetByIdAsync(id);
            if (kullanici == null)
            {
                return Json(new { basarili = false, mesaj = "Kullanıcı bulunamadı." });
            }

            if (kullanici.Id == User.KullaniciId())
            {
                return Json(new { basarili = false, mesaj = "Kendi hesabınızı silemezsiniz." });
            }

            // Silmeden önce dosyalarını al ki diskten de silebilelim
            var dosyalar = await _dosyalar.GetAllAsync(d => d.KullaniciId == id);

            _kullanicilar.Delete(kullanici);
            await _loglar.LogEkle(User.KullaniciId(), "Kullanıcı Silme", $"{kullanici.Email} kullanıcısı ve {dosyalar.Count} dosyası silindi.");
            await _kullanicilar.SaveAsync();

            // Veritabanından silindikten sonra fiziksel dosyaları da sil
            foreach (var dosya in dosyalar)
            {
                _env.DiskSil(dosya.KayitliAd);
            }

            return Json(new { basarili = true, mesaj = "Kullanıcı silindi." });
        }

        // Aynı e-posta başka bir kullanıcıda varsa forma hata ekler.
        // (Düzenlemede kullanıcının kendi e-postası sayılmasın diye Id'si hariç tutulur.)
        private async Task EmailKontrol(KullaniciFormVM vm)
        {
            var email = vm.Email.Trim().ToLower();
            var ayniEmailSayisi = await _kullanicilar.CountAsync(k => k.Email == email && k.Id != vm.Id);
            if (ayniEmailSayisi > 0)
            {
                ModelState.AddModelError(nameof(vm.Email), "Bu e-posta adresi başka bir kullanıcıya ait.");
            }
        }

        // AutoMapper alanları olduğu gibi kopyalar; burada son düzeltmeleri yapıyoruz:
        // boşlukları temizle, e-postayı küçük harfe çevir, rol sadece "Admin" veya "Uye" olabilir.
        private static void AlanlariDuzenle(Kullanici kullanici)
        {
            kullanici.AdSoyad = kullanici.AdSoyad.Trim();
            kullanici.Email = kullanici.Email.Trim().ToLower();

            if (kullanici.Rol != Roller.Admin)
            {
                kullanici.Rol = Roller.Uye;
            }
        }
    }
}
