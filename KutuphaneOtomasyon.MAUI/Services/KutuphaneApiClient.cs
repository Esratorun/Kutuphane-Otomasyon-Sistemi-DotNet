using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using KutuphaneOtomasyon.Core.Models;
using Microsoft.Maui.Devices;
using System.Linq;

namespace KutuphaneOtomasyon.MAUI.Services
{
    public class BookCategoryCount
    {
        public string CategoryName { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class LoginRequest
    {
        public string Tc { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
    }

    public class KutuphaneApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _relativeApiKitapUrl = "api/kitaplar";
        private readonly string _relativeApiUyeUrl = "api/uyeler";
        private readonly string _relativeApiYonetimUrl = "api/yonetimler";
        private readonly string _relativeApiOduncUrl = "api/oduncislemleri";

        public KutuphaneApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        #region Kitap Metotları
        public async Task<List<Kitap>> GetKitaplarAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_relativeApiKitapUrl);
                response.EnsureSuccessStatusCode();
                var kitaplar = await response.Content.ReadFromJsonAsync<List<Kitap>>();
                return kitaplar ?? new List<Kitap>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitaplar çekilirken hata: {ex.Message}");
                return new List<Kitap>();
            }
        }

        public async Task<Kitap?> GetKitapByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_relativeApiKitapUrl}/{id}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Kitap>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitap ID {id} çekilirken hata: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> AddKitapAsync(Kitap kitap)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(_relativeApiKitapUrl, kitap);
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitap eklenirken hata: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateKitapAsync(int id, Kitap kitap)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{_relativeApiKitapUrl}/{id}", kitap);
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitap güncellenirken hata: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteKitapAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_relativeApiKitapUrl}/{id}");
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitap silinirken hata: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Kitap>> SearchKitaplarAsync(string searchText)
        {
            var requestUrl = string.IsNullOrWhiteSpace(searchText)
                ? _relativeApiKitapUrl
                : $"{_relativeApiKitapUrl}/search?query={Uri.EscapeDataString(searchText)}";

            try
            {
                var response = await _httpClient.GetAsync(requestUrl);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<Kitap>>() ?? new List<Kitap>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitap aranırken hata: {ex.Message}");
                return new List<Kitap>();
            }
        }

        public async Task<int> GetKitapSayisiAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_relativeApiKitapUrl}/count");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<int>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Toplam kitap sayısı alınırken hata: {ex.Message}");
                return 0;
            }
        }

        public async Task<List<BookCategoryCount>> GetKitapTurleriAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_relativeApiKitapUrl}/categoriesWithCount");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<BookCategoryCount>>() ?? new List<BookCategoryCount>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitap türleri alınırken hata: {ex.Message}");
                return new List<BookCategoryCount>();
            }
        }
        #endregion

        #region Uye Metotları
        public async Task<List<Uye>> GetUyelerAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_relativeApiUyeUrl);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<Uye>>() ?? new List<Uye>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Üyeler alınırken hata: {ex.Message}");
                return new List<Uye>();
            }
        }

        public async Task<Uye?> GetUyeByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_relativeApiUyeUrl}/{id}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Uye>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Üye ID {id} çekilirken hata: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Uye>> SearchUyelerAsync(string query)
        {
            var requestUrl = string.IsNullOrWhiteSpace(query)
                ? _relativeApiUyeUrl
                : $"{_relativeApiUyeUrl}/search?query={Uri.EscapeDataString(query)}";

            try
            {
                var response = await _httpClient.GetAsync(requestUrl);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<Uye>>() ?? new List<Uye>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Üye aranırken hata: {ex.Message}");
                return new List<Uye>();
            }
        }

        public async Task<Uye> AddUyeAsync(Uye uye)
        {
            var response = await _httpClient.PostAsJsonAsync(_relativeApiUyeUrl, uye);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Uye>();
        }

        public async Task<bool> UpdateUyeAsync(Uye uye)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{_relativeApiUyeUrl}/{uye.Id}", uye);
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Üye güncellenirken hata: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteUyeAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_relativeApiUyeUrl}/{id}");
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Üye silinirken hata: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> LoginUyeAsync(string tc, string sifre)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{_relativeApiUyeUrl}/login", new LoginRequest { Tc = tc, Sifre = sifre });
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Üye girişi sırasında hata: {ex.Message}");
                return false;
            }
        }

        public async Task<int> GetUyeSayisiAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_relativeApiUyeUrl}/count");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<int>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Toplam üye sayısı alınırken hata: {ex.Message}");
                return 0;
            }
        }
        #endregion

        #region OduncIslemleri Metotları
        public async Task<int> GetOduncVerilenKitapSayisiAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_relativeApiOduncUrl}/count");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<int>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ödünç verilen kitap sayısı alınırken hata: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> GetGecikmisKitapSayisiAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_relativeApiOduncUrl}/overdueCount");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<int>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Gecikmiş kitap sayısı alınırken hata: {ex.Message}");
                return 0;
            }
        }

        public async Task<List<OduncIslemi>> GetOduncIslemleriAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_relativeApiOduncUrl);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<OduncIslemi>>() ?? new List<OduncIslemi>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ödünç işlemleri alınırken hata: {ex.Message}");
                return new List<OduncIslemi>();
            }
        }

        public async Task<OduncIslemi> AddOduncIslemiAsync(OduncIslemi yeniIslem)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(_relativeApiOduncUrl, yeniIslem);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<OduncIslemi>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ödünç işlemi eklenirken hata: {ex.Message}");
                return null; 
            }
        }

        public async Task<bool> GeriAlKitapAsync(int oduncIslemiId)
        {
            try
            {
                var response = await _httpClient.PostAsync($"{_relativeApiOduncUrl}/{oduncIslemiId}/gerial", null);
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitap geri alınırken hata: {ex.Message}");
                return false;
            }
        }
        #endregion

        #region Yonetim (Personel/Yönetici) Metotları
        public async Task<bool> LoginYoneticiAsync(string tc, string sifre)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{_relativeApiYonetimUrl}/login", new LoginRequest { Tc = tc, Sifre = sifre });
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Yönetici/personel girişi sırasında hata: {ex.Message}");
                return false;
            }
        }

        public async Task<Yonetim?> GetYoneticiByTcAsync(string tc)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_relativeApiYonetimUrl}/bytc/{tc}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Yonetim>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Yönetici bilgisi TC ile alınırken hata: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Yonetim>> GetPersonellerAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_relativeApiYonetimUrl}/byrole/PERSONEL");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<Yonetim>>() ?? new List<Yonetim>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Personeller alınırken hata: {ex.Message}");
                return new List<Yonetim>();
            }
        }

        public async Task<Yonetim?> GetPersonelByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_relativeApiYonetimUrl}/{id}");
                response.EnsureSuccessStatusCode();
                var personel = await response.Content.ReadFromJsonAsync<Yonetim>();
                return (personel != null && personel.Rol == "PERSONEL") ? personel : null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Personel ID {id} ile alınırken hata: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> AddPersonelAsync(Yonetim personel)
        {
            try
            {
                personel.Rol = "PERSONEL";
                var response = await _httpClient.PostAsJsonAsync(_relativeApiYonetimUrl, personel);
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Personel eklenirken hata: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdatePersonelAsync(int id, Yonetim personel)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{_relativeApiYonetimUrl}/{id}", personel);
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Personel güncellenirken hata: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeletePersonelAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_relativeApiYonetimUrl}/{id}");
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Personel silinirken hata: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Yonetim>> SearchPersonellerAsync(string searchText)
        {
            var requestUrl = string.IsNullOrWhiteSpace(searchText)
                ? $"{_relativeApiYonetimUrl}/byrole/PERSONEL"
                : $"{_relativeApiYonetimUrl}/search?query={Uri.EscapeDataString(searchText)}";

            try
            {
                var response = await _httpClient.GetAsync(requestUrl);
                response.EnsureSuccessStatusCode();
                var results = await response.Content.ReadFromJsonAsync<List<Yonetim>>();
                return results?.Where(p => p.Rol == "PERSONEL").ToList() ?? new List<Yonetim>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Personel aranırken hata: {ex.Message}");
                return new List<Yonetim>();
            }
        }

        public async Task<int> GetPersonelSayisiAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_relativeApiYonetimUrl}/staffCount");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<int>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Personel sayısı alınırken hata: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> GetYoneticiSayisiAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_relativeApiYonetimUrl}/adminCount");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<int>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Yönetici sayısı alınırken hata: {ex.Message}");
                return 0;
            }
        }
        #endregion
    }
}