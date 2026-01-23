using KutuphaneOtomasyon.API.Data; // DbContext'e erişim için gerekli
using KutuphaneOtomasyon.Core.Interfaces; // IKitapService arayüzüne erişim için gerekli
using KutuphaneOtomasyon.Core.Models; // Kitap modeline erişim için gerekli
using Microsoft.EntityFrameworkCore; // DbContext işlemleri için gerekli

namespace KutuphaneOtomasyon.API.Services // Bu sınıfın ait olduğu namespace
{
    // IKitapService arayüzünü uygulayan KitapService sınıfı
    // Bu sınıf, kitaplarla ilgili iş mantığını ve veritabanı operasyonlarını içerir.
    public class KitapService : IKitapService
    {
        private readonly KutuphaneOtomasyonDbContext _context; // Veritabanı bağlamı (DbContext)

        // Constructor: Bağımlılık Enjeksiyonu (DI) ile DbContext'i alır.
        // Bu sayede KitapService, veritabanı işlemleri için _context nesnesini kullanabilir.
        public KitapService(KutuphaneOtomasyonDbContext context)
        {
            _context = context;
        }

        // Tüm kitapları asenkron olarak veritabanından çeker ve bir liste olarak döndürür.
        public async Task<IEnumerable<Kitap>> GetAllKitaplarAsync()
        {
            return await _context.Kitaplar.ToListAsync();
        }

        // Belirli bir ID'ye sahip kitabı asenkron olarak veritabanından bulur ve döndürür.
        public async Task<Kitap> GetKitapByIdAsync(int id)
        {
            return await _context.Kitaplar.FindAsync(id);
        }

        // Yeni bir kitabı veritabanına ekler.
        public async Task AddKitapAsync(Kitap kitap)
        {
            // Kitabı DbContext'e eklemek üzere işaretler.
            _context.Kitaplar.Add(kitap);
            // Değişiklikleri veritabanına kaydeder.
            await _context.SaveChangesAsync();
        }

        // Mevcut bir kitabı veritabanında günceller.
        public async Task UpdateKitapAsync(Kitap kitap)
        {
            // Entity Framework Core'a bu nesnenin güncellendiğini bildirir.
            _context.Entry(kitap).State = EntityState.Modified;
            // Değişiklikleri veritabanına kaydeder.
            await _context.SaveChangesAsync();
        }

        // Belirli bir ID'ye sahip kitabı veritabanından siler.
        public async Task DeleteKitapAsync(int id)
        {
            // Silinecek kitabı ID'ye göre bulur.
            var kitap = await _context.Kitaplar.FindAsync(id);
            if (kitap != null)
            {
                // Kitabı DbContext'ten silmek üzere işaretler.
                _context.Kitaplar.Remove(kitap);
                // Değişiklikleri veritabanına kaydeder.
                await _context.SaveChangesAsync();
            }
        }

        // Belirli bir ID'ye sahip kitabın veritabanında var olup olmadığını asenkron olarak kontrol eder.
        public async Task<bool> KitapExistsAsync(int id)
        {
            return await _context.Kitaplar.AnyAsync(e => e.Id == id);
        }
    }
}
