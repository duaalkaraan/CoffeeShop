using Ders_II.Data;
using Ders_II.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ders_II.Controllers
{
    public class IcecekController : Controller
    {
        private readonly Ders_IIContext _context;
        private readonly IWebHostEnvironment _env;

        public IcecekController(Ders_IIContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private bool AdminMi() => HttpContext.Session.GetString("Rol") == "Admin";

        private IQueryable<IcecekKategori> IcecekKategorileriQuery() =>
            _context.IcecekKategori;

        private IQueryable<Icecek> IcecekQuery() =>
            _context.Icecek.Include(x => x.Kategori);

        public async Task<IActionResult> Index(string? arama)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            ViewData["Title"] = "İçecek Yönetimi";
            ViewData["Subtitle"] = "İçecek ürünleri paneli";
            ViewData["Active"] = "icecek";

            ViewBag.Kategoriler = await IcecekKategorileriQuery()
                .OrderBy(x => x.KategoriAdi)
                .ToListAsync();

            var liste = IcecekQuery();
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
        public async Task<IActionResult> Create([Bind("Id,Baslik,Aciklama,Fiyat,Boyut,KategoriId")] Icecek icecek, IFormFile? resim)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            if (ModelState.IsValid)
            {
                icecek.ResimYolu = await ResimKaydet(resim);
                _context.Icecek.Add(icecek);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Baslik,Aciklama,Fiyat,Boyut,KategoriId,ResimYolu")] Icecek icecek, IFormFile? resim, bool resimSil = false)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");
            if (id != icecek.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (resimSil)
                        icecek.ResimYolu = null;
                    else if (resim != null && resim.Length > 0)
                        icecek.ResimYolu = await ResimKaydet(resim);

                    _context.Icecek.Update(icecek);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Icecek.Any(x => x.Id == id))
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

            var icecek = await _context.Icecek.FindAsync(id);
            if (icecek != null)
                _context.Icecek.Remove(icecek);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> KategoriIndex()
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            ViewData["Title"] = "İçecek Kategorileri";
            ViewData["Subtitle"] = "İçecek kategori düzeni";
            ViewData["Active"] = "icecekkategori";

            return View(await IcecekKategorileriQuery().OrderBy(x => x.KategoriAdi).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KategoriEkle([Bind("Id,KategoriAdi,Aciklama")] IcecekKategori kategori)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            if (ModelState.IsValid)
            {
                _context.IcecekKategori.Add(kategori);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(KategoriIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KategoriSil(int id)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            var kategori = await _context.IcecekKategori.FindAsync(id);
            if (kategori != null)
                _context.IcecekKategori.Remove(kategori);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(KategoriIndex));
        }
    }
}
