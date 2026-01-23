using KutuphaneOtomasyon.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KutuphaneOtomasyon.Core.Interfaces
{
    public interface IOduncIslemiService
    {
        Task<IEnumerable<OduncIslemi>> GetAllOduncIslemleriAsync();
        Task<OduncIslemi> GetOduncIslemiByIdAsync(int id);
        Task AddOduncIslemiAsync(OduncIslemi oduncIslemi);
        Task UpdateOduncIslemiAsync(OduncIslemi oduncIslemi);
        Task DeleteOduncIslemiAsync(int id);
        Task<bool> OduncIslemiExistsAsync(int id);
        Task<bool> GeriAlAsync(int oduncIslemiId); 
    }
}