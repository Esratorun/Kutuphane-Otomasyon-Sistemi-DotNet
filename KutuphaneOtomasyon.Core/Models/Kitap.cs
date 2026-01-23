using System.ComponentModel.DataAnnotations;

namespace KutuphaneOtomasyon.Core.Models
{
    public class Kitap : BaseModel
    {
        [Required(ErrorMessage = "Kitap adı zorunludur.")]
        [MaxLength(200, ErrorMessage = "Kitap adı en fazla 200 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yazar adı zorunludur.")]
        [MaxLength(100, ErrorMessage = "Yazar adı en fazla 100 karakter olabilir.")]
        public string Yazar { get; set; } = string.Empty;

        [MaxLength(50, ErrorMessage = "ISBN en fazla 50 karakter olabilir.")]
        public string ISBN { get; set; } = string.Empty;

        public int SayfaSayisi { get; set; }

        public int BasimYili { get; set; }

        [MaxLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
        public string Aciklama { get; set; } = string.Empty;

        public int MevcutAdet { get; set; }

        [Required(ErrorMessage = "Kitap türü zorunludur.")]
        [MaxLength(50, ErrorMessage = "Kitap türü en fazla 50 karakter olabilir.")]
        public string KitapTuru { get; set; } = string.Empty; 

        [Required(ErrorMessage = "Yayınevi zorunludur.")]
        [MaxLength(100, ErrorMessage = "Yayınevi en fazla 100 karakter olabilir.")]
        public string Yayinevi { get; set; } = string.Empty;
    }
}
