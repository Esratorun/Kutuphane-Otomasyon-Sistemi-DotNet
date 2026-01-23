using KutuphaneOtomasyon.API.Data; // DbContext'e erişim için gerekli
using KutuphaneOtomasyon.Core.Interfaces; // IYonetimService arayüzüne erişim için gerekli
using KutuphaneOtomasyon.Core.Models; // Yonetim modeline erişim için gerekli
using Microsoft.EntityFrameworkCore; // DbContext işlemleri için gerekli

namespace KutuphaneOtomasyon.API.Services // Bu sınıfın ait olduğu namespace
{
    // IYonetimService arayüzünü uygulayan YonetimService sınıfı
    // Bu sınıf, yönetim kullanıcılarıyla ilgili iş mantığını ve veritabanı operasyonlarını içerir.
    public class YonetimService : IYonetimService
    {
        private readonly KutuphaneOtomasyonDbContext _context; // Veritabanı bağlamı (DbContext)

        // Constructor: Bağımlılık Enjeksiyonu (DI) ile DbContext'i alır.
        // Bu sayede YonetimService, veritabanı işlemleri için _context nesnesini kullanabilir.
        public YonetimService(KutuphaneOtomasyonDbContext context)
        {
            _context = context;
        }

        // Tüm yönetim kullanıcılarını asenkron olarak veritabanından çeker ve bir liste olarak döndürür.
        public async Task<IEnumerable<Yonetim>> GetAllYonetimlerAsync()
        {
            return await _context.Yonetimler.ToListAsync();
        }

        // Belirli bir ID'ye sahip yönetim kullanıcısını asenkron olarak veritabanından bulur ve döndürür.
        public async Task<Yonetim> GetYonetimByIdAsync(int id)
        {
            return await _context.Yonetimler.FindAsync(id);
        }

        // Yeni bir yönetim kullanıcısı ekler.
        public async Task AddYonetimAsync(Yonetim yonetim)
        {
            // Yönetim kullanıcısını DbContext'e eklemek üzere işaretler.
            _context.Yonetimler.Add(yonetim);
            // Değişiklikleri veritabanına kaydeder.
            await _context.SaveChangesAsync();
        }

        // Mevcut bir yönetim kullanıcısını veritabanında günceller.
        public async Task UpdateYonetimAsync(Yonetim yonetim)
        {
            // Entity Framework Core'a bu nesnenin güncellendiğini bildirir.
            _context.Entry(yonetim).State = EntityState.Modified;
            // Değişiklikleri veritabanına kaydeder.
            await _context.SaveChangesAsync();
        }

        // Belirli bir ID'ye sahip yönetim kullanıcısını veritabanından siler.
        public async Task DeleteYonetimAsync(int id)
        {
            // Silinecek yönetim kullanıcısını ID'ye göre bulur.
            var yonetim = await _context.Yonetimler.FindAsync(id);
            if (yonetim != null)
            {
                // Yönetim kullanıcısını DbContext'ten silmek üzere işaretler.
                _context.Yonetimler.Remove(yonetim);
                // Değişiklikleri veritabanına kaydeder.
                await _context.SaveChangesAsync();
            }
        }

        // Belirli bir ID'ye sahip yönetim kullanıcısının veritabanında var olup olmadığını asenkron olarak kontrol eder.
        public async Task<bool> YonetimExistsAsync(int id)
        {
            return await _context.Yonetimler.AnyAsync(e => e.Id == id);
        }
    }
}
