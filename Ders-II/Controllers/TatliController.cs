using Ders_II.Data;
using Ders_II.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ders_II.Controllers
{
    public class TatliController : Controller
    {
        private readonly Ders_IIContext _context;
        private readonly IWebHostEnvironment _env;

        public TatliController(Ders_IIContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private bool AdminMi() => HttpContext.Session.GetString("Rol") == "Admin";

        public async Task<IActionResult> Index(string? arama)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            ViewData["Title"] = "Tatlı Yönetimi";
            ViewData["Subtitle"] = "Tatlı ürünleri paneli";
            ViewData["Active"] = "tatli";

            ViewBag.Kategoriler = await _context.TatliKategori
                .OrderBy(x => x.KategoriAdi)
                .ToListAsync();

            var liste = _context.Tatli.Include(x => x.Kategori).AsQueryable();
            if (!string.IsNullOrWhiteSpace(arama))
            {
                liste = liste.Where(x =>
                    x.Baslik!.Contains(arama) ||
                    x.Kategori!.KategoriAdi!.Contains(arama));
            }

            var sonuc = await liste.OrderBy(x => x.Baslik).ToListAsync();

            ViewBag.ToplamUrun = sonuc.Count;
            ViewBag.KategoriSayisi = sonuc.Select(x => x.KategoriId).Distinct().Count();
            ViewBag.EnDusukFiyat = sonuc.Any() ? sonuc.Min(x => x.Fiyat) : 0;
            ViewBag.EnYuksekFiyat = sonuc.Any() ? sonuc.Max(x => x.Fiyat) : 0;

            return View(sonuc);
        }

        private async Task<string?> ResimKaydet(IFormFile? resim)
        {
            if (resim == null || resim.Length == 0) return null;

            var klasor = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(klasor);

            var dosyaAdi = Guid.NewGuid() + Path.GetExtension(resim.FileName);
            var tamYol = Path.Combine(klasor, dosyaAdi);

            using var stream = new FileStream(tamYol, FileMode.Create);
            await resim.CopyToAsync(stream);

            return "/uploads/" + dosyaAdi;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle([Bind("Id,Baslik,Aciklama,Fiyat,KategoriId")] Tatli tatli, IFormFile? resim)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            if (ModelState.IsValid)
            {
                tatli.ResimYolu = await ResimKaydet(resim);
                _context.Add(tatli);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, [Bind("Id,Baslik,Aciklama,Fiyat,KategoriId,ResimYolu")] Tatli tatli, IFormFile? resim, bool resimSil = false)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");
            if (id != tatli.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (resimSil)
                        tatli.ResimYolu = null;
                    else if (resim != null && resim.Length > 0)
                        tatli.ResimYolu = await ResimKaydet(resim);

                    _context.Update(tatli);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Tatli.Any(x => x.Id == id))
                        return NotFound();

                    throw;
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Sil")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SilOnayla(int id)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            var tatli = await _context.Tatli.FindAsync(id);
            if (tatli != null)
                _context.Tatli.Remove(tatli);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> KategoriIndex()
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            ViewData["Title"] = "Tatlı Kategorileri";
            ViewData["Subtitle"] = "Tatlı kategori düzeni";
            ViewData["Active"] = "tatlikategori";

            return View(await _context.TatliKategori.OrderBy(x => x.KategoriAdi).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KategoriEkle([Bind("Id,KategoriAdi,Aciklama")] TatliKategori kategori)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            if (ModelState.IsValid)
            {
                _context.Add(kategori);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(KategoriIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KategoriSil(int id)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            var kategori = await _context.TatliKategori.FindAsync(id);
            if (kategori != null)
                _context.TatliKategori.Remove(kategori);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(KategoriIndex));
        }
    }
}
