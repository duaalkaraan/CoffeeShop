using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ders_II.Data;
using System;
using System.Linq;

namespace Ders_II.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new Ders_IIContext(
                serviceProvider.GetRequiredService<DbContextOptions<Ders_IIContext>>()))
            {
                if (!context.KahveKategori.Any())
                {
                    context.KahveKategori.AddRange(
                        new KahveKategori { KategoriAdi = "Sıcak İçecekler", Aciklama = "Sıcak kahve çeşitleri" },
                        new KahveKategori { KategoriAdi = "Soğuk İçecekler", Aciklama = "Soğuk kahve çeşitleri" },
                        new KahveKategori { KategoriAdi = "Espresso Bazlı", Aciklama = "Espresso ile hazırlanan içecekler" },
                        new KahveKategori { KategoriAdi = "Türk Kahvesi", Aciklama = "Geleneksel Türk kahveleri" },
                        new KahveKategori { KategoriAdi = "Mevsimlik", Aciklama = "Mevsime özel içecekler" }
                    );
                    context.SaveChanges();
                }

                if (!context.TatliKategori.Any())
                {
                    context.TatliKategori.AddRange(
                        new TatliKategori { KategoriAdi = "Pasta & Kek", Aciklama = "Pasta ve kek çeşitleri" },
                        new TatliKategori { KategoriAdi = "Çikolatalı", Aciklama = "Çikolata bazlı tatlılar" },
                        new TatliKategori { KategoriAdi = "Waffle & Krep", Aciklama = "Waffle ve krep çeşitleri" },
                        new TatliKategori { KategoriAdi = "Kurabiye & Muffin", Aciklama = "Kurabiye ve muffin çeşitleri" }
                    );
                    context.SaveChanges();
                }

                if (!context.Kahve.Any())
                {
                    var sicak = context.KahveKategori.First(k => k.KategoriAdi == "Sıcak İçecekler").Id;
                    var espresso = context.KahveKategori.First(k => k.KategoriAdi == "Espresso Bazlı").Id;
                    var turk = context.KahveKategori.First(k => k.KategoriAdi == "Türk Kahvesi").Id;
                    var soguk = context.KahveKategori.First(k => k.KategoriAdi == "Soğuk İçecekler").Id;

                    context.Kahve.AddRange(
                        new Kahve { Baslik = "Türk Kahvesi", Aciklama = "Geleneksel tarife göre pişirilmiş", Fiyat = 120.00m, Boyut = "Fincan", KategoriId = turk },
                        new Kahve { Baslik = "Menengiç Kahvesi", Aciklama = "Doğal menengiç ile hazırlanan özel kahve", Fiyat = 180.00m, Boyut = "Fincan", KategoriId = turk },
                        new Kahve { Baslik = "Dibek Kahvesi", Aciklama = "Dibekte dövülerek hazırlanan kahve", Fiyat = 220.00m, Boyut = "Fincan", KategoriId = turk },
                        new Kahve { Baslik = "Espresso", Aciklama = "Yoğun ve güçlü saf kahve", Fiyat = 110.00m, Boyut = "Küçük", KategoriId = espresso },
                        new Kahve { Baslik = "Americano", Aciklama = "Espresso üzerine sıcak su", Fiyat = 115.00m, Boyut = "Orta", KategoriId = espresso },
                        new Kahve { Baslik = "Cappuccino", Aciklama = "Espresso, buharla ısıtılmış süt ve süt köpüğü", Fiyat = 150.00m, Boyut = "Orta", KategoriId = espresso },
                        new Kahve { Baslik = "Latte", Aciklama = "Espresso ve bol sütlü içecek", Fiyat = 155.00m, Boyut = "Büyük", KategoriId = espresso },
                        new Kahve { Baslik = "Filtre Kahve", Aciklama = "Yavaş demlenen filtre kahve", Fiyat = 95.00m, Boyut = "Orta", KategoriId = sicak },
                        new Kahve { Baslik = "Sahlep", Aciklama = "Kışın vazgeçilmezi sıcak sahlep", Fiyat = 135.00m, Boyut = "Büyük", KategoriId = sicak },
                        new Kahve { Baslik = "Soğuk Brew", Aciklama = "12 saat soğuk demlenmiş kahve", Fiyat = 160.00m, Boyut = "Büyük", KategoriId = soguk }
                    );
                    context.SaveChanges();
                }

                if (!context.Tatli.Any())
                {
                    var pasta = context.TatliKategori.First(k => k.KategoriAdi == "Pasta & Kek").Id;
                    var cikolata = context.TatliKategori.First(k => k.KategoriAdi == "Çikolatalı").Id;
                    var waffle = context.TatliKategori.First(k => k.KategoriAdi == "Waffle & Krep").Id;
                    var kurabiye = context.TatliKategori.First(k => k.KategoriAdi == "Kurabiye & Muffin").Id;

                    context.Tatli.AddRange(
                        new Tatli { Baslik = "Cheesecake", Aciklama = "Kremalı cheesecake, çilek soslu", Fiyat = 95.00m, KategoriId = pasta },
                        new Tatli { Baslik = "Tiramisu", Aciklama = "İtalyan usulü tiramisu", Fiyat = 110.00m, KategoriId = pasta },
                        new Tatli { Baslik = "Muffin", Aciklama = "Çikolata parçacıklı muffin", Fiyat = 55.00m, KategoriId = pasta },
                        new Tatli { Baslik = "Brownie", Aciklama = "Sıcak çikolatalı brownie, dondurma ile", Fiyat = 85.00m, KategoriId = cikolata },
                        new Tatli { Baslik = "Sufle", Aciklama = "Sıcak çikolata sufle", Fiyat = 130.00m, KategoriId = cikolata },
                        new Tatli { Baslik = "Waffle", Aciklama = "Nutella ve muz ile", Fiyat = 120.00m, KategoriId = waffle },
                        new Tatli { Baslik = "Krep", Aciklama = "Nutella ve çilek ile", Fiyat = 90.00m, KategoriId = waffle },
                        new Tatli { Baslik = "Kurabiye", Aciklama = "Ev yapımı tereyağlı kurabiye", Fiyat = 45.00m, KategoriId = kurabiye }
                    );
                    context.SaveChanges();
                }

                // ÖNEMLİ: Kullanici seed'i Tatli bloğunun DIŞINDA olmalı
                if (!context.Kullanici.Any())
                {
                    context.Kullanici.AddRange(
                        new Kullanici
                        {
                            AdSoyad = "Admin",
                            Email = "admin@test.com",
                            Sifre = "1234",
                            Rol = "Admin"
                        },
                        new Kullanici
                        {
                            AdSoyad = "Test Müşteri",
                            Email = "musteri@test.com",
                            Sifre = "1234",
                            Rol = "Müşteri"
                        }
                    );
                    context.SaveChanges();
                }
            }
        }
    }
}