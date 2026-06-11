using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ders_II.Models
{
    // Musterilerin verdigi siparisleri temsil eden sinif
    public class Siparis
    {
        public int Id { get; set; }

        [Display(Name = "Musteri Numarasi")]
        public string? MusteriId { get; set; }

        [Display(Name = "Siparis Tarihi")]
        public DateTime SiparisTarihi { get; set; } = DateTime.Now;

        [Display(Name = "Toplam Tutar")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ToplamTutar { get; set; }

        [Display(Name = "Durum")]
        public string Durum { get; set; } = "Hazirlaniyor";

        // Hediye ve teslimat bilgileri
        [Display(Name = "Hediye mi?")]
        public bool HediyeMi { get; set; }

        [Display(Name = "Hediye Mesaji")]
        public string? HediyeMesaji { get; set; }

        [Display(Name = "Teslimat Adresi")]
        [Required(ErrorMessage = "Lutfen teslimat adresi giriniz")]
        public string? Adres { get; set; }

        [Display(Name = "Teslim Edilecek Kisi")]
        public string? TeslimatKisi { get; set; }

        [Display(Name = "Teslimat Telefonu")]
        public string? TeslimatTelefonu { get; set; }

        public ICollection<SiparisDetay>? SiparisDetaylari { get; set; }
    }
}
