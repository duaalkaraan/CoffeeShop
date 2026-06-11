using System.ComponentModel.DataAnnotations;

namespace Ders_II.Models
{
    // Kullanıcı bilgilerini tutan basit sınıf
    public class Kullanici
    {
        public int Id { get; set; }

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Lütfen adınızı giriniz")]
        public string? AdSoyad { get; set; }

        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta adresi gereklidir")]
        [EmailAddress(ErrorMessage = "Geçersiz e-posta formatı")]
        public string? Email { get; set; }

        [Display(Name = "Şifre")]
        [Required(ErrorMessage = "Şifre gereklidir")]
        [DataType(DataType.Password)]
        public string? Sifre { get; set; }

        [Display(Name = "Rol")]
        public string Rol { get; set; } = "Müşteri"; // Admin veya Müşteri
    }
}