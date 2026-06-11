using System.ComponentModel.DataAnnotations;

namespace Ders_II.Models
{
    public class Ayar
    {
        public int Id { get; set; }

        [Display(Name = "Marka Adı")]
        [Required]
        public string MarkaAdi { get; set; } = "CoffeeShop";

        [Display(Name = "Kısa Açıklama")]
        public string? KisaAciklama { get; set; }

        [Display(Name = "Telefon")]
        public string? Telefon { get; set; }

        [Display(Name = "E-posta")]
        public string? Email { get; set; }

        [Display(Name = "Adres")]
        public string? Adres { get; set; }

        [Display(Name = "Çalışma Saatleri")]
        public string? CalismaSaatleri { get; set; }

        [Display(Name = "Teslimat Notu")]
        public string? TeslimatNotu { get; set; }

        [Display(Name = "Instagram")]
        public string? InstagramUrl { get; set; }

        [Display(Name = "Teslimat Aktif")]
        public bool TeslimatAktif { get; set; } = true;

        [Display(Name = "Hediye Siparişi Aktif")]
        public bool HediyeSiparisiAktif { get; set; } = true;
    }
}
