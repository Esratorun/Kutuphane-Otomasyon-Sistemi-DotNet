using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System;

namespace KutuphaneOtomasyon.MAUI.Services
{
    public class OduncIslemleriApiClient
    {
        private readonly HttpClient _httpClient;

        public OduncIslemleriApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<int> GetTotalLoanedBooksCountAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<int>("api/odunc/toplamodunckitapsayisi");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata (ödünç kitap sayısı): {ex.Message}");
                return 0;
            }
        }

        public async Task<int> GetOverdueBooksCountAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<int>("api/odunc/gecikmiskitapsayisi");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata (gecikmiş kitap sayısı): {ex.Message}");
                return 0;
            }
        }
    }
}
