using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Diagnostics;
using KutuphaneOtomasyon.Core.Models; 

namespace KutuphaneOtomasyon.MAUI.Services
{
    public class YoneticiApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseApiUrl = "https://localhost:7105/api/Yonetimler"; 

        public YoneticiApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
            Debug.WriteLine($"YoneticiApiClient oluşturuldu. Base URL: {_baseApiUrl}");
        }

        public async Task<bool> LoginYoneticiAsync(string tc, string sifre)
        {
            Debug.WriteLine($"LoginYoneticiAsync çağrıldı. TC: {tc}");
            try
            {
                var loginRequest = new { Tc = tc, Sifre = sifre };
                var response = await _httpClient.PostAsJsonAsync($"{_baseApiUrl}/login", loginRequest);

                if (response.IsSuccessStatusCode)
                {
                    Debug.WriteLine("Yönetici girişi API'den başarılı yanıt aldı.");
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"Yönetici girişi API'den başarısız yanıt aldı. Durum Kodu: {response.StatusCode}, Hata: {errorContent}");
                    return false;
                }
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"Yönetici girişi sırasında HTTP isteği hatası oluştu: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Yönetici girişi sırasında beklenmeyen bir hata oluştu: {ex.Message}");
                return false;
            }
        }
        public async Task<Yonetim?> GetYoneticiByTcAsync(string tc)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseApiUrl}/bytc/{tc}");
                response.EnsureSuccessStatusCode();
                var yonetici = await response.Content.ReadFromJsonAsync<Yonetim>();
                Debug.WriteLine($"Yönetici bilgileri çekildi: {yonetici?.Ad} {yonetici?.Soyad}");
                return yonetici;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Yönetici bilgileri çekilirken hata: {ex.Message}");
                return null;
            }
        }

        public async Task<int> GetTotalStaffCountAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseApiUrl}/staffCount");
                response.EnsureSuccessStatusCode();
                var count = await response.Content.ReadFromJsonAsync<int>();
                Debug.WriteLine($"Toplam personel sayısı çekildi: {count}");
                return count;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Toplam personel sayısı çekilirken hata: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> GetTotalAdminCountAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseApiUrl}/adminCount");
                response.EnsureSuccessStatusCode();
                var count = await response.Content.ReadFromJsonAsync<int>();
                Debug.WriteLine($"Toplam yönetici sayısı çekildi: {count}");
                return count;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Toplam yönetici sayısı çekilirken hata: {ex.Message}");
                return 0;
            }
        }
    }
}
