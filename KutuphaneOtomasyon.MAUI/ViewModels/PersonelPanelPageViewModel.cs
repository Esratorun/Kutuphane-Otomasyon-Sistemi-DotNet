using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.MAUI.Services;
using KutuphaneOtomasyon.MAUI.Views;
using System.Diagnostics;
using System.Threading.Tasks;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    [QueryProperty(nameof(Tc), "tc")]
    public partial class PersonelPanelPageViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;

        [ObservableProperty]
        private string tc;

        async partial void OnTcChanged(string value)
        {
            await LoadPanelData();
        }

        [ObservableProperty]
        private string personelAdiSoyadi = "Personel";

        [ObservableProperty]
        private int toplamKitapSayisi;

        [ObservableProperty]
        private int toplamUyeSayisi;

        [ObservableProperty]
        bool isBusy;

        public PersonelPanelPageViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [RelayCommand]
        private async Task LoadPanelData()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                if (!string.IsNullOrEmpty(Tc))
                {
                    var personel = await _apiClient.GetYoneticiByTcAsync(Tc);
                    if (personel != null)
                    {
                        PersonelAdiSoyadi = $"{personel.Ad} {personel.Soyad}";
                    }
                }

                ToplamKitapSayisi = await _apiClient.GetKitapSayisiAsync();
                ToplamUyeSayisi = await _apiClient.GetUyeSayisiAsync();

                Debug.WriteLine("Personel paneli verileri yüklendi.");
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine($"Personel paneli verileri yüklenirken hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", "Panel verileri yüklenemedi.", "Tamam");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToKitaplarPage() => await Shell.Current.GoToAsync(nameof(KitaplarPage));

        [RelayCommand]
        private async Task GoToUyelerPage() => await Shell.Current.GoToAsync(nameof(UyelerPage));

        [RelayCommand]
        private async Task GoToOduncVerilenKitaplar() => await Shell.Current.GoToAsync(nameof(OduncListesiPage));

        [RelayCommand]
        private async Task GoToOduncVermePage() => await Shell.Current.GoToAsync(nameof(OduncVermePage));

        [RelayCommand]
        private async Task Logout() => await Shell.Current.GoToAsync($"//{nameof(GirisPage)}");
    }
}