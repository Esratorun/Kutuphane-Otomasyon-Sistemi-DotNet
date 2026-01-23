using KutuphaneOtomasyon.Core.Models; 

namespace KutuphaneOtomasyon.Core.Interfaces 
{
    // Kitaplarla ilgili iş mantığı operasyonlarını tanımlayan arayüz
    public interface IKitapService
    {
        Task<IEnumerable<Kitap>> GetAllKitaplarAsync();

        Task<Kitap> GetKitapByIdAsync(int id);

        Task AddKitapAsync(Kitap kitap);

        Task UpdateKitapAsync(Kitap kitap);

        Task DeleteKitapAsync(int id);

        Task<bool> KitapExistsAsync(int id);
    }
}
