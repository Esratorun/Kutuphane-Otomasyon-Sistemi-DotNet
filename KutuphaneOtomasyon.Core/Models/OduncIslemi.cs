using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KutuphaneOtomasyon.Core.Models
{
    public class OduncIslemi : BaseModel
    {
        [Required]
        public int KitapId { get; set; }

        [ForeignKey("KitapId")]
        public Kitap? Kitap { get; set; }

        [Required]
        public int UyeId { get; set; }

        [ForeignKey("UyeId")]
        public Uye? Uye { get; set; } 

        [Required]
        public DateTime AlisTarihi { get; set; }

        public DateTime? TeslimTarihi { get; set; }

        [Required] 
        public TeslimDurumu Durum { get; set; }

        public static implicit operator bool(OduncIslemi v)
        {
            throw new NotImplementedException();
        }
    }

    public enum TeslimDurumu
    {
        TeslimEdildi,
        TeslimEdilmedi,
        Gecikmis
    }
}
