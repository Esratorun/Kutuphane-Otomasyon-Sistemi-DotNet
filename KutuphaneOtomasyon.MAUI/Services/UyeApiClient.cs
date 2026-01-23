using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using KutuphaneOtomasyon.Core.Models;
using System.Diagnostics;
using System;

namespace KutuphaneOtomasyon.MAUI.Services
{
    public class UyeApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseApiUrl = "https://localhost:7105/api/Uyeler";

        public UyeApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
            Debug.WriteLine($"UyeApiClient oluşturuldu. Base URL: {_baseApiUrl}");
        }

        public async Task<bool> RegisterUyeAsync(Uye uye)
        {
            Debug.WriteLine($"RegisterUyeAsync çağrıldı. Üye Email: {uye?.Email}");
            try
            {
                var response = await _httpClient.PostAsJsonAsync(_baseApiUrl, uye);
                Debug.WriteLine($"Üye kayıt API yanıtı alındı. Durum Kodu: {response.StatusCode}");
                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"Üye kaydedilirken HTTP isteği hatası oluştu: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Üye kaydedilirken genel hata oluştu: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> LoginUyeAsync(string tc, string sifre)
        {
            Debug.WriteLine($"LoginUyeAsync çağrıldı. TC: {tc}");
            try
            {
                var loginRequest = new { Tc = tc, Sifre = sifre };
                var response = await _httpClient.PostAsJsonAsync($"{_baseApiUrl}/login", loginRequest);

                if (response.IsSuccessStatusCode)
                {
                    Debug.WriteLine("Üye girişi başarılı.");
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"Üye girişi başarısız. Durum Kodu: {response.StatusCode}, Hata: {errorContent}");
                    return false;
                }
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"Üye girişi sırasında HTTP isteği hatası oluştu: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Üye girişi sırasında genel hata oluştu: {ex.Message}");
                return false;
            }
        }

        /// Toplam üye sayısını API'den çeker.
  
        public async Task<int> GetTotalMembersCountAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseApiUrl}/count");
                response.EnsureSuccessStatusCode();
                var count = await response.Content.ReadFromJsonAsync<int>();
                Debug.WriteLine($"Toplam üye sayısı çekildi: {count}");
                return count;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Toplam üye sayısı çekilirken hata: {ex.Message}");
                return 0;
            }
        }
    }
}
