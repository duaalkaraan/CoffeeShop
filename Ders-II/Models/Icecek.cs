using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ders_II.Models
{
    public class Icecek
    {
        public int Id { get; set; }

        [Display(Name = "İçecek Adı")]
        [Required]
        public string? Baslik { get; set; }

        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Display(Name = "Fiyat")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Fiyat { get; set; }

        [Display(Name = "Boyut")]
        public string? Boyut { get; set; }

        [Display(Name = "Resim")]
        public string? ResimYolu { get; set; }

        [Display(Name = "Kategori")]
        public int KategoriId { get; set; }
        public IcecekKategori? Kategori { get; set; }
    }
}
