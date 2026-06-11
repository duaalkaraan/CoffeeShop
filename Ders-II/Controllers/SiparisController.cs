using Ders_II.Data;
using Ders_II.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Ders_II.Controllers
{
    public class SiparisController : Controller
    {
        private readonly Ders_IIContext _context;

        public SiparisController(Ders_IIContext context)
        {
            _context = context;
        }

        private bool AdminMi() => HttpContext.Session.GetString("Rol") == "Admin";

        public async Task<IActionResult> Index(string? durum, string? arama, DateTime? tarih)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            ViewData["Title"] = "Sipariş Yönetimi";
            ViewData["Subtitle"] = "Gelen siparişleri buradan takip edebilirsiniz";
            ViewData["Active"] = "siparis";

            List<Models.Siparis> siparisler;
            try
            {
                siparisler = await LoadSiparislerAsync();
            }
            catch (SqlException ex) when (ex.Message.Contains("TeslimatKisi") || ex.Message.Contains("TeslimatTelefonu"))
            {
                _context.Database.ExecuteSqlRaw("""
                    IF COL_LENGTH('Siparis', 'TeslimatKisi') IS NULL
                        ALTER TABLE Siparis ADD TeslimatKisi nvarchar(max) NULL;
                    IF COL_LENGTH('Siparis', 'TeslimatTelefonu') IS NULL
                        ALTER TABLE Siparis ADD TeslimatTelefonu nvarchar(max) NULL;
                    """);
                siparisler = await LoadSiparislerAsync();
            }

            if (!string.IsNullOrWhiteSpace(durum))
                siparisler = siparisler.Where(x => x.Durum == durum).ToList();

            if (tarih.HasValue)
                siparisler = siparisler.Where(x => x.SiparisTarihi.Date == tarih.Value.Date).ToList();

            var kullaniciIdleri = siparisler
                .Where(x => !string.IsNullOrWhiteSpace(x.MusteriId))
                .Select(x => x.MusteriId!)
                .Distinct()
                .ToList();

            var idMap = kullaniciIdleri
                .Select(x => int.TryParse(x, out var id) ? id : (int?)null)
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .ToList();

            var kullanicilar = await _context.Kullanici
                .Where(x => idMap.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id.ToString(), x => x.AdSoyad ?? "Müşteri");

            var model = siparisler.Select(x => new SiparisAdminViewModel
            {
                Id = x.Id,
                MusteriAdi = !string.IsNullOrWhiteSpace(x.MusteriId) && kullanicilar.TryGetValue(x.MusteriId!, out var ad)
                    ? ad
                    : "Müşteri",
                SiparisTarihi = x.SiparisTarihi,
                Durum = x.Durum,
                ToplamTutar = x.ToplamTutar,
                HediyeMi = x.HediyeMi,
                HediyeMesaji = x.HediyeMesaji,
                Adres = x.Adres,
                TeslimatKisi = x.TeslimatKisi,
                TeslimatTelefonu = x.TeslimatTelefonu,
                ToplamKalem = x.SiparisDetaylari?.Sum(d => d.Adet) ?? 0,
                Detaylar = x.SiparisDetaylari?.Select(d => new SiparisDetayAdminViewModel
                {
                    UrunAdi = d.Kahve?.Baslik ?? d.Icecek?.Baslik ?? d.Tatli?.Baslik ?? "Ürün",
                    UrunTipi = d.KahveId != null ? "Kahve" : d.IcecekId != null ? "İçecek" : "Tatlı",
                    Adet = d.Adet,
                    Fiyat = d.Fiyat
                }).ToList() ?? new List<SiparisDetayAdminViewModel>()
            }).ToList();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                var q = arama.Trim().ToLowerInvariant();
                model = model.Where(x =>
                    x.MusteriAdi.ToLowerInvariant().Contains(q) ||
                    x.Id.ToString().Contains(q) ||
                    (x.TeslimatKisi ?? string.Empty).ToLowerInvariant().Contains(q) ||
                    x.Detaylar.Any(d => d.UrunAdi.ToLowerInvariant().Contains(q))).ToList();
            }

            ViewBag.ToplamSiparis = model.Count;
            ViewBag.BekleyenSiparis = model.Count(x => x.Durum == "Hazırlanıyor");
            ViewBag.HediyeSiparis = model.Count(x => x.HediyeMi);
            ViewBag.Ciro = model.Sum(x => x.ToplamTutar);
            ViewBag.SeciliDurum = durum ?? string.Empty;
            ViewBag.SeciliArama = arama ?? string.Empty;
            ViewBag.SeciliTarih = tarih?.ToString("yyyy-MM-dd") ?? string.Empty;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumGuncelle(int id, string durum)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            var siparis = await _context.Siparis.FindAsync(id);
            if (siparis == null) return RedirectToAction(nameof(Index));

            siparis.Durum = string.IsNullOrWhiteSpace(durum) ? siparis.Durum : durum;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            if (!AdminMi()) return RedirectToAction("Index", "Giris");

            var siparis = await _context.Siparis
                .Include(x => x.SiparisDetaylari)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (siparis != null)
            {
                if (siparis.SiparisDetaylari != null && siparis.SiparisDetaylari.Any())
                    _context.SiparisDetay.RemoveRange(siparis.SiparisDetaylari);

                _context.Siparis.Remove(siparis);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private Task<List<Models.Siparis>> LoadSiparislerAsync()
        {
            return _context.Siparis
                .Include(x => x.SiparisDetaylari!)
                    .ThenInclude(x => x.Kahve)
                .Include(x => x.SiparisDetaylari!)
                    .ThenInclude(x => x.Icecek)
                .Include(x => x.SiparisDetaylari!)
                    .ThenInclude(x => x.Tatli)
                .OrderByDescending(x => x.SiparisTarihi)
                .ToListAsync();
        }
    }
}
