namespace KutuphaneOtomasyon.Core.Models
{
    public class Bildirim
    {
        public string Mesaj { get; set; }
        public BildirimTuru Turu { get; set; }
        public DateTime Tarih { get; set; }
    }

    public enum BildirimTuru
    {
        Hatirlatma, 
        Gecikme     
    }
}