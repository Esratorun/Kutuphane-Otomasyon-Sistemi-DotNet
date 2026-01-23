using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.Core.Models;
using KutuphaneOtomasyon.MAUI.Services;
using KutuphaneOtomasyon.MAUI.Views;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    [QueryProperty(nameof(Tc), "tc")]
    public partial class UyePanelPageViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;

        [ObservableProperty]
        private string tc;


        [ObservableProperty]
        private Uye uye;

        public string AdSoyad => Uye is null ? "" : $"{Uye.Ad} {Uye.Soyad}";

        [ObservableProperty]
        private bool isBusy;

        public UyePanelPageViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
            Uye = new Uye();
        }

        [RelayCommand]
        private async Task LoadUyeDataAsync()
        {
            if (string.IsNullOrEmpty(Tc) || IsBusy) return;

            IsBusy = true;
            try
            {
                var sonuclar = await _apiClient.SearchUyelerAsync(Tc);
                var bulunanUye = sonuclar.FirstOrDefault(u => u.Tc == Tc);

                if (bulunanUye != null)
                {
                    Uye = bulunanUye;
                    OnPropertyChanged(nameof(AdSoyad));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Üye bilgileri yüklenirken hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", "Kullanıcı bilgileri yüklenemedi.", "Tamam");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task Duzenle()
        {
            if (Uye == null || Uye.Id == 0) return;
            await Shell.Current.GoToAsync($"{nameof(UyeDuzenleEkleModal)}?UyeId={Uye.Id}");
        }

        [RelayCommand]
        private async Task GoToOduncKitaplarim()
        {
            if (Uye == null || Uye.Id == 0) return;
            await Shell.Current.GoToAsync($"{nameof(OduncKitaplarimPage)}?UyeId={Uye.Id}");
        }

        [RelayCommand]
        private async Task GoToKitapGecmisim()
        {
            if (Uye == null || Uye.Id == 0) return;
            await Shell.Current.GoToAsync($"{nameof(KitapGecmisimPage)}?UyeId={Uye.Id}");
        }

        [RelayCommand]
        private async Task GoToKitapArama()
        {
            await Shell.Current.GoToAsync(nameof(UyeKitapAramaPage));
        }

        [RelayCommand]
        private async Task GoToBildirimler()
        {
            if (Uye == null || Uye.Id == 0) return;
            await Shell.Current.GoToAsync($"{nameof(BildirimlerPage)}?UyeId={Uye.Id}");
        }

        [RelayCommand]
        private async Task Logout()
        {
            await Shell.Current.GoToAsync($"//{nameof(GirisPage)}");
        }
    }
}