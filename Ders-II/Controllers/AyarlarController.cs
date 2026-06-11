using Ders_II.Data;
using Ders_II.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ders_II.Controllers
{
    public class AyarlarController : Controller
    {
        private readonly Ders_IIContext _context;

        public AyarlarController(Ders_IIContext context)
        {
            _context = context;
        }

        private bool AdminMi() => HttpContext.Session.GetString("Rol") == "Admin";

        public async Task<IActionResult> Index()
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            ViewData["Title"] = "Ayarlar";
            ViewData["Subtitle"] = "Kafe bilgilerini ve servis ayarlarını güncelleyin";
            ViewData["Active"] = "ayarlar";

            var ayar = await _context.Ayar.FirstOrDefaultAsync();
            if (ayar == null)
            {
                ayar = new Ayar
                {
                    MarkaAdi = "CoffeeShop",
                    KisaAciklama = "Kahve, içecek ve tatlı vitrini",
                    CalismaSaatleri = "Her gün 09:00 - 23:00",
                    TeslimatNotu = "Siparişler ortalama 30 dakika içinde hazırlanır."
                };
                _context.Ayar.Add(ayar);
                await _context.SaveChangesAsync();
            }

            return View(ayar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Ayar model)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            ViewData["Title"] = "Ayarlar";
            ViewData["Subtitle"] = "Kafe bilgilerini ve servis ayarlarını güncelleyin";
            ViewData["Active"] = "ayarlar";

            if (!ModelState.IsValid)
                return View(model);

            var mevcut = await _context.Ayar.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (mevcut == null)
            {
                _context.Ayar.Add(model);
            }
            else
            {
                mevcut.MarkaAdi = model.MarkaAdi;
                mevcut.KisaAciklama = model.KisaAciklama;
                mevcut.Telefon = model.Telefon;
                mevcut.Email = model.Email;
                mevcut.Adres = model.Adres;
                mevcut.CalismaSaatleri = model.CalismaSaatleri;
                mevcut.TeslimatNotu = model.TeslimatNotu;
                mevcut.InstagramUrl = model.InstagramUrl;
                mevcut.TeslimatAktif = model.TeslimatAktif;
                mevcut.HediyeSiparisiAktif = model.HediyeSiparisiAktif;
            }

            await _context.SaveChangesAsync();
            ViewBag.Basarili = true;

            return View(model);
        }
    }
}
