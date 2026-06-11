using System.ComponentModel.DataAnnotations;

namespace Ders_II.Models
{
    public class IcecekKategori
    {
        public int Id { get; set; }

        [Display(Name = "Kategori Adı")]
        [Required]
        public string? KategoriAdi { get; set; }

        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        public ICollection<Icecek>? Icecekler { get; set; }
    }
}
