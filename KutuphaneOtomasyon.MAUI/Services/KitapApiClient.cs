using KutuphaneOtomasyon.Core.Models; 
using System.Diagnostics; 
using System.Net.Http.Json; 

namespace KutuphaneOtomasyon.MAUI.Services 
{
    // Kitaplarla ilgili API çağrılarını yönetecek istemci sınıfı
    public class KitapApiClient
    {
        private readonly HttpClient _httpClient; // HTTP istekleri göndermek için HttpClient nesnesi
        private readonly string _baseApiUrl = "https://localhost:7105/api/Kitaplar"; 

        public KitapApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
            Debug.WriteLine($"KitapApiClient oluşturuldu. Base URL: {_baseApiUrl}"); 
        }

        public async Task<List<Kitap>> GetKitaplarAsync()
        {
            Debug.WriteLine($"GetKitaplarAsync çağrıldı. Hedef URL: {_baseApiUrl}"); 
            try
            {
                // API'nin GetKitaplar endpoint'ine GET isteği gönderir
                var response = await _httpClient.GetAsync(_baseApiUrl);
                Debug.WriteLine($"API yanıtı alındı. Durum Kodu: {response.StatusCode}");

                response.EnsureSuccessStatusCode(); 

                var kitaplar = await response.Content.ReadFromJsonAsync<List<Kitap>>();
                Debug.WriteLine($"JSON yanıtı başarıyla çözümlendi. Kitap sayısı: {kitaplar?.Count ?? 0}"); 
                return kitaplar;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitaplar çekilirken hata oluştu: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                return new List<Kitap>();
            }
        }

        public async Task<Kitap> GetKitapByIdAsync(int id)
        {
            Debug.WriteLine($"GetKitapByIdAsync çağrıldı. Hedef URL: {_baseApiUrl}/{id}"); 
            try
            {
                var response = await _httpClient.GetAsync($"{_baseApiUrl}/{id}");
                Debug.WriteLine($"API yanıtı alındı. Durum Kodu: {response.StatusCode}"); 
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Kitap>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitap (ID: {id}) çekilirken hata oluştu: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                return null;
            }
        }

        // Yeni bir kitabı API'ye asenkron olarak ekler
        public async Task<Kitap> AddKitapAsync(Kitap kitap)
        {
            Debug.WriteLine($"AddKitapAsync çağrıldı. Kitap Adı: {kitap?.Ad}"); 
            try
            {
                var response = await _httpClient.PostAsJsonAsync(_baseApiUrl, kitap);
                Debug.WriteLine($"API yanıtı alındı. Durum Kodu: {response.StatusCode}"); 
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Kitap>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitap eklenirken hata oluştu: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                return null;
            }
        }

        // Mevcut bir kitabı API'de asenkron olarak günceller
        public async Task UpdateKitapAsync(Kitap kitap)
        {
            Debug.WriteLine($"UpdateKitapAsync çağrıldı. Kitap ID: {kitap?.Id}"); 
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{_baseApiUrl}/{kitap.Id}", kitap);
                Debug.WriteLine($"API yanıtı alındı. Durum Kodu: {response.StatusCode}"); 
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitap (ID: {kitap.Id}) güncellenirken hata oluştu: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            }
        }

        // Belirli bir ID'ye sahip kitabı API'den asenkron olarak siler
        public async Task DeleteKitapAsync(int id)
        {
            Debug.WriteLine($"DeleteKitapAsync çağrıldı. Kitap ID: {id}"); 
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseApiUrl}/{id}");
                Debug.WriteLine($"API yanıtı alındı. Durum Kodu: {response.StatusCode}"); 
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitap (ID: {id}) silinirken hata oluştu: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            }
        }
    }
}
