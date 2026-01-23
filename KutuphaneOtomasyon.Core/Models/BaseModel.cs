using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 

namespace KutuphaneOtomasyon.Core.Models
{
    public class BaseModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int Id { get; set; }

        [Required] 
        public DateTime KayitTarihi { get; set; } = DateTime.Now; 

        public DateTime? GuncellemeTarihi { get; set; } 

        [MaxLength(450)]
        
        public string? KaydedenId { get; set; } 

        [MaxLength(450)]
        public string? GuncelleyenId { get; set; } 
    }
}
