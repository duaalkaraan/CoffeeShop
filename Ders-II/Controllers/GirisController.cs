using Microsoft.AspNetCore.Mvc;
using Ders_II.Data;
using Ders_II.Models;

namespace Ders_II.Controllers
{
    public class GirisController : Controller
    {
        private readonly Ders_IIContext _context;

        public GirisController(Ders_IIContext context)
        {
            _context = context;
        }

        // Ana giriş sayfası - 3 buton
        public IActionResult Index()
        {
            var rol = HttpContext.Session.GetString("Rol");
            if (rol == "Admin") return RedirectToAction("Index", "Kahve");
            return RedirectToAction("Index", "Home");
        }

        // Admin giriş sayfasını göster
        public IActionResult AdminGiris()
        {
            return View();
        }

        // Admin giriş kontrolü
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminKontrol(string email, string sifre)
        {
            var kullanici = _context.Kullanici.FirstOrDefault(u => u.Email == email && u.Sifre == sifre && u.Rol == "Admin");

            if (kullanici != null)
            {
                HttpContext.Session.SetString("KullaniciAd", kullanici.AdSoyad!);
                HttpContext.Session.SetString("KullaniciId", kullanici.Id.ToString());
                HttpContext.Session.SetString("Rol", kullanici.Rol);
                return RedirectToAction("Index", "Kahve");
            }

            ViewBag.Hata = "Hatalı e-posta veya şifre, ya da yönetici yetkisi yok.";
            return View("AdminGiris");
        }

        // Müşteri giriş/kayıt sayfasını göster
        public IActionResult MusteriGiris()
        {
            return View();
        }

        // Müşteri giriş kontrolü
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Kontrol(string email, string sifre)
        {
            var kullanici = _context.Kullanici.FirstOrDefault(u => u.Email == email && u.Sifre == sifre);

            if (kullanici != null)
            {
                // Admin bu sayfadan giriş yapmaya çalışırsa admin paneline yönlendir
                HttpContext.Session.SetString("KullaniciAd", kullanici.AdSoyad!);
                HttpContext.Session.SetString("KullaniciId", kullanici.Id.ToString());
                HttpContext.Session.SetString("Rol", kullanici.Rol);

                if (kullanici.Rol == "Admin")
                    return RedirectToAction("Index", "Kahve");

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Hata = "E-posta veya şifre hatalı!";
            return View("MusteriGiris");
        }

        // Yeni müşteri kaydı
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KayitOl(Kullanici kullanici)
        {
            // E-posta daha önce kullanılmış mı kontrol et
            if (_context.Kullanici.Any(u => u.Email == kullanici.Email))
            {
                ViewBag.Hata = "Bu e-posta adresi zaten kayıtlı.";
                ViewBag.Tab = "kayit";
                return View("MusteriGiris");
            }

            if (ModelState.IsValid)
            {
                kullanici.Rol = "Müşteri";
                _context.Add(kullanici);
                await _context.SaveChangesAsync();

                // Kayıt sonrası otomatik giriş
                HttpContext.Session.SetString("KullaniciAd", kullanici.AdSoyad!);
                HttpContext.Session.SetString("KullaniciId", kullanici.Id.ToString());
                HttpContext.Session.SetString("Rol", kullanici.Rol);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Tab = "kayit";
            return View("MusteriGiris");
        }

        // Çıkış işlemi
        public IActionResult Cikis()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Giris");
        }
    }
}
