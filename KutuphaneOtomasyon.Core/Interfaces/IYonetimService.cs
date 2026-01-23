using KutuphaneOtomasyon.Core.Models; 

namespace KutuphaneOtomasyon.Core.Interfaces
{
    // Yönetim kullanıcılarıyla ilgili iş mantığı operasyonlarını tanımlayan arayüz
    public interface IYonetimService
    {
        Task<IEnumerable<Yonetim>> GetAllYonetimlerAsync();
        Task<Yonetim> GetYonetimByIdAsync(int id);
        Task AddYonetimAsync(Yonetim yonetim);
        Task UpdateYonetimAsync(Yonetim yonetim);
        Task DeleteYonetimAsync(int id);
        Task<bool> YonetimExistsAsync(int id);
    }
}
