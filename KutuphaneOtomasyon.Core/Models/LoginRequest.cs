
using System.ComponentModel.DataAnnotations; 
namespace KutuphaneOtomasyon.Core.Models
{
    
    public class LoginRequest
    {
        [Required(ErrorMessage = "TC Kimlik Numarası zorunludur.")]
        public string Tc { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        public string Sifre { get; set; } = string.Empty;
    }
}
