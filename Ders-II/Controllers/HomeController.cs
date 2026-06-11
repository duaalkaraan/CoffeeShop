using Ders_II.Data;
using Ders_II.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Text.Json;

namespace Ders_II.Controllers
{
    public class HomeController : Controller
    {
        private readonly Ders_IIContext _context;
        private const string CartSessionKey = "Sepet";

        public HomeController(Ders_IIContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("Rol") == "Admin")
                return RedirectToAction("Index", "Kahve");

            ViewBag.Kahveler = await _context.Kahve
                .Include(k => k.Kategori)
                .OrderBy(k => k.Kategori!.KategoriAdi)
                .ThenBy(k => k.Baslik)
                .ToListAsync();

            ViewBag.Icecekler = await _context.Icecek
                .Include(i => i.Kategori)
                .OrderBy(i => i.Kategori!.KategoriAdi)
                .ThenBy(i => i.Baslik)
                .ToListAsync();

            ViewBag.Tatlilar = await _context.Tatli
                .Include(t => t.Kategori)
                .OrderBy(t => t.Kategori!.KategoriAdi)
                .ThenBy(t => t.Baslik)
                .ToListAsync();

            ViewBag.KahveKategorileri = await _context.KahveKategori
                .OrderBy(k => k.KategoriAdi)
                .ToListAsync();

            ViewBag.IcecekKategorileri = await _context.IcecekKategori
                .OrderBy(i => i.KategoriAdi)
                .ToListAsync();

            ViewBag.TatliKategorileri = await _context.TatliKategori
                .OrderBy(t => t.KategoriAdi)
                .ToListAsync();

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UrunDetay(string tip, int id)
        {
            if (string.Equals(tip, "kahve", StringComparison.OrdinalIgnoreCase))
            {
                var kahve = await _context.Kahve
                    .Include(k => k.Kategori)
                    .FirstOrDefaultAsync(k => k.Id == id);

                if (kahve == null)
                    return NotFound(new { success = false, message = "Ürün bulunamadı." });

                return Json(new
                {
                    success = true,
                    product = new
                    {
                        id = kahve.Id,
                        type = "kahve",
                        name = kahve.Baslik,
                        description = kahve.Aciklama,
                        price = kahve.Fiyat,
                        size = kahve.Boyut,
                        sizeOptions = new[] { "Küçük", "Orta", "Büyük", "Fincan" },
                        imageUrl = kahve.ResimYolu,
                        category = kahve.Kategori?.KategoriAdi
                    }
                });
            }

            if (string.Equals(tip, "icecek", StringComparison.OrdinalIgnoreCase))
            {
                var icecek = await _context.Icecek
                    .Include(i => i.Kategori)
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (icecek == null)
                    return NotFound(new { success = false, message = "Ürün bulunamadı." });

                return Json(new
                {
                    success = true,
                    product = new
                    {
                        id = icecek.Id,
                        type = "icecek",
                        name = icecek.Baslik,
                        description = icecek.Aciklama,
                        price = icecek.Fiyat,
                        size = icecek.Boyut,
                        sizeOptions = new[] { "Küçük", "Orta", "Büyük" },
                        imageUrl = icecek.ResimYolu,
                        category = icecek.Kategori?.KategoriAdi
                    }
                });
            }

            if (string.Equals(tip, "tatli", StringComparison.OrdinalIgnoreCase))
            {
                var tatli = await _context.Tatli
                    .Include(t => t.Kategori)
                    .FirstOrDefaultAsync(t => t.Id == id);

                if (tatli == null)
                    return NotFound(new { success = false, message = "Ürün bulunamadı." });

                return Json(new
                {
                    success = true,
                    product = new
                    {
                        id = tatli.Id,
                        type = "tatli",
                        name = tatli.Baslik,
                        description = tatli.Aciklama,
                        price = tatli.Fiyat,
                        size = (string?)null,
                        imageUrl = tatli.ResimYolu,
                        category = tatli.Kategori?.KategoriAdi
                    }
                });
            }

            return BadRequest(new { success = false, message = "Geçersiz ürün tipi." });
        }

        [HttpGet]
        public IActionResult Sepet()
        {
            return Json(BuildCartResponse(GetCart()));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SepeteEkle([FromBody] CartRequest request)
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("KullaniciId")))
                return Unauthorized(new { success = false, message = "Sepete eklemek için önce giriş yapın." });

            if (request is null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Tip))
                return BadRequest(new { success = false, message = "Geçersiz istek." });

            var tip = request.Tip.Trim().ToLowerInvariant();
            var cart = GetCart();
            var normalizedSize = request.SecilenBoyut?.Trim() ?? string.Empty;

            var existingItem = cart.FirstOrDefault(i =>
                i.ProductId == request.Id &&
                i.ProductType == tip &&
                (i.Size ?? string.Empty) == normalizedSize);

            if (existingItem != null)
            {
                existingItem.Quantity += Math.Max(1, request.Quantity);
                SaveCart(cart);
                return Json(new { success = true, message = "Ürün sepette güncellendi.", cart = BuildCartResponse(cart) });
            }

            if (tip == "kahve")
            {
                if (string.IsNullOrWhiteSpace(normalizedSize))
                    return BadRequest(new { success = false, message = "Lütfen kahve boyutu seçin." });

                var kahve = await _context.Kahve.Include(k => k.Kategori).FirstOrDefaultAsync(k => k.Id == request.Id);
                if (kahve == null)
                    return NotFound(new { success = false, message = "Ürün bulunamadı." });

                cart.Add(new CartItemData
                {
                    ProductId = kahve.Id,
                    ProductType = tip,
                    Name = kahve.Baslik ?? "Kahve",
                    Description = kahve.Aciklama,
                    ImageUrl = kahve.ResimYolu,
                    CategoryName = kahve.Kategori?.KategoriAdi,
                    Size = normalizedSize,
                    UnitPrice = kahve.Fiyat,
                    Quantity = Math.Max(1, request.Quantity)
                });
            }
            else if (tip == "icecek")
            {
                if (string.IsNullOrWhiteSpace(normalizedSize))
                    return BadRequest(new { success = false, message = "Lütfen içecek boyutu seçin." });

                var icecek = await _context.Icecek.Include(i => i.Kategori).FirstOrDefaultAsync(i => i.Id == request.Id);
                if (icecek == null)
                    return NotFound(new { success = false, message = "Ürün bulunamadı." });

                cart.Add(new CartItemData
                {
                    ProductId = icecek.Id,
                    ProductType = tip,
                    Name = icecek.Baslik ?? "İçecek",
                    Description = icecek.Aciklama,
                    ImageUrl = icecek.ResimYolu,
                    CategoryName = icecek.Kategori?.KategoriAdi,
                    Size = normalizedSize,
                    UnitPrice = icecek.Fiyat,
                    Quantity = Math.Max(1, request.Quantity)
                });
            }
            else if (tip == "tatli")
            {
                var tatli = await _context.Tatli.Include(t => t.Kategori).FirstOrDefaultAsync(t => t.Id == request.Id);
                if (tatli == null)
                    return NotFound(new { success = false, message = "Ürün bulunamadı." });

                cart.Add(new CartItemData
                {
                    ProductId = tatli.Id,
                    ProductType = tip,
                    Name = tatli.Baslik ?? "Tatlı",
                    Description = tatli.Aciklama,
                    ImageUrl = tatli.ResimYolu,
                    CategoryName = tatli.Kategori?.KategoriAdi,
                    UnitPrice = tatli.Fiyat,
                    Quantity = Math.Max(1, request.Quantity)
                });
            }
            else
            {
                return BadRequest(new { success = false, message = "Geçersiz ürün tipi." });
            }

            SaveCart(cart);
            return Json(new { success = true, message = "Ürün sepete eklendi.", cart = BuildCartResponse(cart) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SepetAdetGuncelle([FromBody] CartRequest request)
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("KullaniciId")))
                return Unauthorized(new { success = false, message = "Bu işlem için giriş yapın." });

            if (request is null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Tip))
                return BadRequest(new { success = false, message = "Geçersiz istek." });

            var tip = request.Tip.Trim().ToLowerInvariant();
            var cart = GetCart();
            var item = cart.FirstOrDefault(i =>
                i.ProductId == request.Id &&
                i.ProductType == tip &&
                (i.Size ?? string.Empty) == (request.SecilenBoyut ?? string.Empty));

            if (item == null)
                return NotFound(new { success = false, message = "Sepet ürünü bulunamadı." });

            item.Quantity = request.Quantity <= 0 ? 1 : request.Quantity;
            SaveCart(cart);

            return Json(new { success = true, message = "Sepet güncellendi.", cart = BuildCartResponse(cart) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SepettenSil([FromBody] CartRequest request)
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("KullaniciId")))
                return Unauthorized(new { success = false, message = "Bu işlem için giriş yapın." });

            if (request is null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Tip))
                return BadRequest(new { success = false, message = "Geçersiz istek." });

            var tip = request.Tip.Trim().ToLowerInvariant();
            var cart = GetCart();
            cart.RemoveAll(i =>
                i.ProductId == request.Id &&
                i.ProductType == tip &&
                (i.Size ?? string.Empty) == (request.SecilenBoyut ?? string.Empty));
            SaveCart(cart);

            return Json(new { success = true, message = "Ürün sepetten çıkarıldı.", cart = BuildCartResponse(cart) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SiparisTamamla([FromBody] CheckoutPayload payload)
        {
            var kullaniciId = HttpContext.Session.GetString("KullaniciId");
            if (string.IsNullOrWhiteSpace(kullaniciId))
                return Unauthorized(new { success = false, message = "Sipariş vermek için giriş yapın." });

            var cart = GetCart();
            if (!cart.Any())
                return BadRequest(new { success = false, message = "Sepetiniz boş." });

            if (payload is null || string.IsNullOrWhiteSpace(payload.Address))
                return BadRequest(new { success = false, message = "Teslimat adresi zorunludur." });

            if (payload.IsGift && string.IsNullOrWhiteSpace(payload.RecipientName))
                return BadRequest(new { success = false, message = "Birine gönder seçeneğinde alıcı adı gerekli." });

            var siparis = new Siparis
            {
                MusteriId = kullaniciId,
                SiparisTarihi = DateTime.Now,
                ToplamTutar = cart.Sum(i => i.UnitPrice * i.Quantity),
                Durum = "Hazırlanıyor",
                HediyeMi = payload.IsGift,
                HediyeMesaji = payload.GiftMessage,
                Adres = payload.Address.Trim(),
                TeslimatKisi = payload.IsGift ? payload.RecipientName?.Trim() : HttpContext.Session.GetString("KullaniciAd"),
                TeslimatTelefonu = payload.IsGift ? payload.RecipientPhone?.Trim() : null,
                SiparisDetaylari = cart.Select(i => new SiparisDetay
                {
                    KahveId = i.ProductType == "kahve" ? i.ProductId : null,
                    IcecekId = i.ProductType == "icecek" ? i.ProductId : null,
                    TatliId = i.ProductType == "tatli" ? i.ProductId : null,
                    Adet = i.Quantity,
                    Fiyat = i.UnitPrice
                }).ToList()
            };

            _context.Siparis.Add(siparis);
            await _context.SaveChangesAsync();

            SaveCart(new List<CartItemData>());

            return Json(new
            {
                success = true,
                message = "Siparişiniz alındı.",
                orderNumber = siparis.Id,
                cart = BuildCartResponse(new List<CartItemData>())
            });
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private List<CartItemData> GetCart()
        {
            var json = HttpContext.Session.GetString(CartSessionKey);
            return string.IsNullOrWhiteSpace(json)
                ? new List<CartItemData>()
                : JsonSerializer.Deserialize<List<CartItemData>>(json) ?? new List<CartItemData>();
        }

        private void SaveCart(List<CartItemData> cart)
        {
            HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
        }

        private object BuildCartResponse(List<CartItemData> cart)
        {
            return new
            {
                items = cart.Select(i => new
                {
                    type = i.ProductType,
                    id = i.ProductId,
                    name = i.Name,
                    description = i.Description,
                    imageUrl = i.ImageUrl,
                    category = i.CategoryName,
                    size = i.Size,
                    unitPrice = i.UnitPrice,
                    quantity = i.Quantity,
                    lineTotal = i.UnitPrice * i.Quantity
                }),
                itemCount = cart.Sum(i => i.Quantity),
                subtotal = cart.Sum(i => i.UnitPrice * i.Quantity)
            };
        }

        public class CartRequest
        {
            public int Id { get; set; }
            public string Tip { get; set; } = string.Empty;
            public int Quantity { get; set; } = 1;
            public string? SecilenBoyut { get; set; }
        }

        public class CheckoutPayload
        {
            public string Address { get; set; } = string.Empty;
            public bool IsGift { get; set; }
            public string? GiftMessage { get; set; }
            public string? RecipientName { get; set; }
            public string? RecipientPhone { get; set; }
        }

        private class CartItemData
        {
            public string ProductType { get; set; } = string.Empty;
            public int ProductId { get; set; }
            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }
            public string? ImageUrl { get; set; }
            public string? CategoryName { get; set; }
            public string? Size { get; set; }
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
        }
    }
}

