using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ders_II.Models
{
    // Bir siparisteki her bir urun satirini temsil eder
    public class SiparisDetay
    {
        public int Id { get; set; }
        public int SiparisId { get; set; }
        public int? KahveId { get; set; }
        public int? IcecekId { get; set; }
        public int? TatliId { get; set; }

        [Display(Name = "Adet")]
        public int Adet { get; set; }

        [Display(Name = "Birim Fiyat")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Fiyat { get; set; }

        public Siparis? Siparis { get; set; }
        public Kahve? Kahve { get; set; }
        public Icecek? Icecek { get; set; }
        public Tatli? Tatli { get; set; }
    }
}
