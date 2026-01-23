using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.Core.Models;
using KutuphaneOtomasyon.MAUI.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    [QueryProperty(nameof(UyeId), "UyeId")]
    public partial class KitapGecmisimViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;

        [ObservableProperty]
        private int uyeId;

        [ObservableProperty]
        private bool isBusy;

        public ObservableCollection<OduncIslemi> GecmisIslemler { get; } = new();

        public KitapGecmisimViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [RelayCommand]
        private async Task LoadGecmisIslemlerAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                GecmisIslemler.Clear();
                var tumIslemler = await _apiClient.GetOduncIslemleriAsync();
                var uyeIslemleri = tumIslemler.Where(i => i.UyeId == UyeId).OrderByDescending(i => i.AlisTarihi).ToList();

                foreach (var islem in uyeIslemleri)
                {
                    GecmisIslemler.Add(islem);
                }
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine($"Kitap geçmişi yüklenirken hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", "Kitap geçmişiniz yüklenemedi.", "Tamam");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}