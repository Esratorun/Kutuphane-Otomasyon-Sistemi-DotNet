using KutuphaneOtomasyon.API.Data; // DbContext'e erişim için gerekli
using KutuphaneOtomasyon.Core.Interfaces; // IUyeService arayüzüne erişim için gerekli
using KutuphaneOtomasyon.Core.Models; // Uye modeline erişim için gerekli
using Microsoft.EntityFrameworkCore; // DbContext işlemleri için gerekli

namespace KutuphaneOtomasyon.API.Services // Bu sınıfın ait olduğu namespace
{
    // IUyeService arayüzünü uygulayan UyeService sınıfı
    // Bu sınıf, üyelerle ilgili iş mantığını ve veritabanı operasyonlarını içerir.
    public class UyeService : IUyeService
    {
        private readonly KutuphaneOtomasyonDbContext _context; // Veritabanı bağlamı (DbContext)

        // Constructor: Bağımlılık Enjeksiyonu (DI) ile DbContext'i alır.
        // Bu sayede UyeService, veritabanı işlemleri için _context nesnesini kullanabilir.
        public UyeService(KutuphaneOtomasyonDbContext context)
        {
            _context = context;
        }

        // Tüm üyeleri asenkron olarak veritabanından çeker ve bir liste olarak döndürür.
        public async Task<IEnumerable<Uye>> GetAllUyelerAsync()
        {
            return await _context.Uyeler.ToListAsync();
        }

        // Belirli bir ID'ye sahip üyeyi asenkron olarak veritabanından bulur ve döndürür.
        public async Task<Uye> GetUyeByIdAsync(int id)
        {
            return await _context.Uyeler.FindAsync(id);
        }

        // Yeni bir üyeyi veritabanına ekler.
        public async Task AddUyeAsync(Uye uye)
        {
            // Üyeyi DbContext'e eklemek üzere işaretler.
            _context.Uyeler.Add(uye);
            // Değişiklikleri veritabanına kaydeder.
            await _context.SaveChangesAsync();
        }

        // Mevcut bir üyeyi veritabanında günceller.
        public async Task UpdateUyeAsync(Uye uye)
        {
            // Entity Framework Core'a bu nesnenin güncellendiğini bildirir.
            _context.Entry(uye).State = EntityState.Modified;
            // Değişiklikleri veritabanına kaydeder.
            await _context.SaveChangesAsync();
        }

        // Belirli bir ID'ye sahip üyeyi veritabanından siler.
        public async Task DeleteUyeAsync(int id)
        {
            // Silinecek üyeyi ID'ye göre bulur.
            var uye = await _context.Uyeler.FindAsync(id);
            if (uye != null)
            {
                // Üyeyi DbContext'ten silmek üzere işaretler.
                _context.Uyeler.Remove(uye);
                // Değişiklikleri veritabanına kaydeder.
                await _context.SaveChangesAsync();
            }
        }

        // Belirli bir ID'ye sahip üyenin veritabanında var olup olmadığını asenkron olarak kontrol eder.
        public async Task<bool> UyeExistsAsync(int id)
        {
            return await _context.Uyeler.AnyAsync(e => e.Id == id);
        }
    }
}
