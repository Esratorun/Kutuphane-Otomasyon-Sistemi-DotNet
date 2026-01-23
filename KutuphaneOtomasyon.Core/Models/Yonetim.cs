using System.ComponentModel.DataAnnotations;

namespace KutuphaneOtomasyon.Core.Models
{
    public class Yonetim : BaseModel
    {
        [Required(ErrorMessage = "Ad zorunludur.")]
        [MaxLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
        public string Ad { get; set; }

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [MaxLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir.")]
        public string Soyad { get; set; }

        [Required(ErrorMessage = "TC Kimlik Numarası zorunludur.")]
        [MaxLength(11, ErrorMessage = "TC Kimlik Numarası 11 karakter olmalıdır.")]
        [MinLength(11, ErrorMessage = "TC Kimlik Numarası 11 karakter olmalıdır.")]
        public string Tc { get; set; }

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [MaxLength(20, ErrorMessage = "Telefon numarası en fazla 20 karakter olabilir.")]
        public string Telefon { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [MaxLength(100, ErrorMessage = "E-posta adresi en fazla 100 karakter olabilir.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [MaxLength(255, ErrorMessage = "Şifre en fazla 255 karakter olabilir.")]
        public string Sifre { get; set; }
        [Required]
        [MaxLength(50)] 
        public string Rol { get; set; } = string.Empty; 
    }
}