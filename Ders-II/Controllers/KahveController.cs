using Ders_II.Data;
using Ders_II.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ders_II.Controllers
{
    public class KahveController : Controller
    {
        private readonly Ders_IIContext _context;
        private readonly IWebHostEnvironment _env;

        public KahveController(Ders_IIContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private bool AdminMi() => HttpContext.Session.GetString("Rol") == "Admin";

        private IQueryable<KahveKategori> KahveKategorileriQuery() =>
            _context.KahveKategori.Where(x => !x.KategoriAdi!.ToLower().Contains("içecek"));

        private IQueryable<Kahve> KahveQuery() =>
            _context.Kahve
                .Include(x => x.Kategori)
                .Where(x => x.Kategori != null && !x.Kategori.KategoriAdi!.ToLower().Contains("içecek"));

        public async Task<IActionResult> Index(string? arama)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            ViewData["Title"] = "Kahve Yönetimi";
            ViewData["Subtitle"] = "Kahve ürünleri paneli";
            ViewData["Active"] = "kahve";

            ViewBag.Kategoriler = await KahveKategorileriQuery()
                .OrderBy(x => x.KategoriAdi)
                .ToListAsync();

            var liste = KahveQuery();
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
        public async Task<IActionResult> Create([Bind("Id,Baslik,Aciklama,Fiyat,Boyut,KategoriId")] Kahve kahve, IFormFile? resim)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            if (ModelState.IsValid)
            {
                kahve.ResimYolu = await ResimKaydet(resim);
                _context.Add(kahve);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Baslik,Aciklama,Fiyat,Boyut,KategoriId,ResimYolu")] Kahve kahve, IFormFile? resim, bool resimSil = false)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");
            if (id != kahve.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (resimSil)
                        kahve.ResimYolu = null;
                    else if (resim != null && resim.Length > 0)
                        kahve.ResimYolu = await ResimKaydet(resim);

                    _context.Update(kahve);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Kahve.Any(x => x.Id == id))
                        return NotFound();

                    throw;
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            var kahve = await _context.Kahve.FindAsync(id);
            if (kahve != null)
                _context.Kahve.Remove(kahve);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> KategoriIndex()
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            ViewData["Title"] = "Kahve Kategorileri";
            ViewData["Subtitle"] = "Kahve kategori düzeni";
            ViewData["Active"] = "kahvekategori";

            return View(await KahveKategorileriQuery().OrderBy(x => x.KategoriAdi).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KategoriEkle([Bind("Id,KategoriAdi,Aciklama")] KahveKategori kategori)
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

            var kategori = await _context.KahveKategori.FindAsync(id);
            if (kategori != null)
                _context.KahveKategori.Remove(kategori);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(KategoriIndex));
        }
    }
}
