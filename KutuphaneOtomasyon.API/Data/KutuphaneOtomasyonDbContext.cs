using KutuphaneOtomasyon.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneOtomasyon.API.Data
{
    public class KutuphaneOtomasyonDbContext : DbContext
    {
        public KutuphaneOtomasyonDbContext(DbContextOptions<KutuphaneOtomasyonDbContext> options) : base(options)
        {
        }

        public DbSet<Kitap> Kitaplar { get; set; }
        public DbSet<Yonetim> Yonetimler { get; set; } 
        public DbSet<Uye> Uyeler { get; set; }
        public DbSet<OduncIslemi> OduncIslemleri { get; set; }

        // Model ilişkilerini ve örnek verileri burada yapılandırıyoruz
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Örnek Kitap verileri
            modelBuilder.Entity<Kitap>().HasData(
                new Kitap
                {
                    Id = 1,
                    Ad = "Sefiller",
                    Yazar = "Victor Hugo",
                    ISBN = "978-0451419439",
                    SayfaSayisi = 1488,
                    KaydedenId = "System",
                    BasimYili = 1862,
                    Aciklama = "Klasik Roman",
                    KitapTuru = "Roman",
                    Yayinevi = "İş Bankası",
                    MevcutAdet = 10,
                    KayitTarihi = new DateTime(2024, 01, 10, 10, 00, 00), // Sabit tarih
                    GuncellemeTarihi = null,
                    GuncelleyenId = null
                },
                new Kitap
                {
                    Id = 2,
                    Ad = "Suç ve Ceza",
                    Yazar = "Fyodor Dostoyevski",
                    ISBN = "978-0451529145",
                    SayfaSayisi = 672,
                    KaydedenId = "System",
                    BasimYili = 1866,
                    Aciklama = "Psikolojik Roman",
                    KitapTuru = "Roman",
                    Yayinevi = "Can Yayınları",
                    MevcutAdet = 5,
                    KayitTarihi = new DateTime(2024, 01, 10, 10, 00, 00), // Sabit tarih
                    GuncellemeTarihi = null,
                    GuncelleyenId = null
                }
            );

    
 
        }
    }
}
