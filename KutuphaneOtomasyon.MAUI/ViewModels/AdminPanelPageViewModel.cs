using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.MAUI.Services;
using KutuphaneOtomasyon.MAUI.Views;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    [QueryProperty(nameof(Tc), "tc")]
    public partial class AdminPanelPageViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;

        [ObservableProperty]
        private string tc;

        [ObservableProperty]
        private string adminAdiSoyadi = "Yönetici";

        [ObservableProperty] int toplamKitapSayisi;
        [ObservableProperty] int oduncVerilenKitapSayisi;
        [ObservableProperty] int gecikmisKitapSayisi;
        [ObservableProperty] int toplamUyeSayisi;
        [ObservableProperty] int personelSayisi;
        [ObservableProperty] int yoneticiSayisi;
        [ObservableProperty] ObservableCollection<BookCategoryCount> kitapTurleri;

        public AdminPanelPageViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
            KitapTurleri = new ObservableCollection<BookCategoryCount>();
        }

        [RelayCommand]
        private async Task LoadDashboardData()
        {
            try
            {
                if (!string.IsNullOrEmpty(Tc))
                {
                    var yonetici = await _apiClient.GetYoneticiByTcAsync(Tc);
                    if (yonetici != null)
                    {
                        AdminAdiSoyadi = $"{yonetici.Ad} {yonetici.Soyad}";
                    }
                }

                ToplamKitapSayisi = await _apiClient.GetKitapSayisiAsync();
                OduncVerilenKitapSayisi = await _apiClient.GetOduncVerilenKitapSayisiAsync();
                GecikmisKitapSayisi = await _apiClient.GetGecikmisKitapSayisiAsync();
                ToplamUyeSayisi = await _apiClient.GetUyeSayisiAsync();
                PersonelSayisi = await _apiClient.GetPersonelSayisiAsync();
                YoneticiSayisi = await _apiClient.GetYoneticiSayisiAsync();

                var categories = await _apiClient.GetKitapTurleriAsync();
                KitapTurleri.Clear();
                foreach (var category in categories)
                {
                    KitapTurleri.Add(category);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Dashboard verileri yüklenirken hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", "Panel verileri yüklenemedi.", "Tamam");
            }
        }

 
        [RelayCommand]
        async Task GoToBooks() => await Shell.Current.GoToAsync(nameof(KitaplarPage));

        [RelayCommand]
        async Task GoToMembers() => await Shell.Current.GoToAsync(nameof(UyelerPage));

        [RelayCommand]
        async Task GoToStaff() => await Shell.Current.GoToAsync(nameof(PersonellerPage));

        [RelayCommand]
        async Task Logout()
        {
            await Shell.Current.GoToAsync($"//{nameof(GirisPage)}");
        }
    }
}