using KutuphaneOtomasyon.Core.Models; 

namespace KutuphaneOtomasyon.Core.Interfaces
{
    // Üyelerle ilgili iş mantığı operasyonlarını tanımlayan arayüz
    public interface IUyeService
    {
        Task<IEnumerable<Uye>> GetAllUyelerAsync();
        Task<Uye> GetUyeByIdAsync(int id);
        Task AddUyeAsync(Uye uye);
        Task UpdateUyeAsync(Uye uye);
        Task DeleteUyeAsync(int id);
        Task<bool> UyeExistsAsync(int id);
    }
}
