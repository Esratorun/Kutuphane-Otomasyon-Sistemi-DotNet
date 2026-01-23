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
    public partial class OduncKitaplarimViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;

        [ObservableProperty]
        private int uyeId;

        [ObservableProperty]
        private bool isBusy;

        public ObservableCollection<OduncIslemi> OduncAlinanlar { get; } = new();

        public OduncKitaplarimViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [RelayCommand]
        private async Task LoadOduncKitaplarAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                OduncAlinanlar.Clear();

                var tumIslemler = await _apiClient.GetOduncIslemleriAsync();
                var uyeIslemleri = tumIslemler.Where(i => i.UyeId == UyeId).ToList();

                foreach (var islem in uyeIslemleri)
                {
                    OduncAlinanlar.Add(islem);
                }
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine($"Ödünç kitaplar yüklenirken hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", "Ödünç aldığınız kitaplar yüklenemedi.", "Tamam");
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