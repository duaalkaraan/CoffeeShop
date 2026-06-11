using System.ComponentModel.DataAnnotations;

namespace Ders_II.Models
{
    public class TatliKategori
    {
        public int Id { get; set; }

        [Display(Name = "Kategori Adı")]
        [Required]
        public string? KategoriAdi { get; set; }

        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        public ICollection<Tatli>? Tatlilar { get; set; }
    }
}