using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.Core.Models;
using KutuphaneOtomasyon.Core.Models; 
using KutuphaneOtomasyon.MAUI.Services;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    [QueryProperty(nameof(UyeId), "UyeId")]
    public partial class BildirimlerViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;

        [ObservableProperty]
        private int uyeId;

        public ObservableCollection<Bildirim> BildirimListesi { get; } = new();

        [ObservableProperty]
        private bool isBusy;

        public BildirimlerViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [RelayCommand]
        private async Task LoadBildirimlerAsync()
        {
            if (IsBusy || UyeId == 0) return;
            IsBusy = true;
            try
            {
                BildirimListesi.Clear();

                var tumOduncIslemleri = await _apiClient.GetOduncIslemleriAsync();
                var uyeninOduncKitaplari = tumOduncIslemleri.Where(i => i.UyeId == UyeId && i.Durum != TeslimDurumu.TeslimEdildi);

                foreach (var islem in uyeninOduncKitaplari)
                {
                    // Gecikmiş kitaplar için bildirim oluştur
                    if (islem.Durum == TeslimDurumu.Gecikmis)
                    {
                        BildirimListesi.Add(new Bildirim
                        {
                            Mesaj = $"'{islem.Kitap.Ad}' adlı kitabın teslim tarihi geçti. Lütfen en kısa sürede iade ediniz.",
                            Turu = BildirimTuru.Gecikme,
                            Tarih = islem.TeslimTarihi.GetValueOrDefault()
                        });
                    }
                    // Teslim tarihine son 1 gün kalanlar için bildirim oluştur
                    else if (islem.TeslimTarihi.HasValue && (islem.TeslimTarihi.Value.Date - DateTime.Now.Date).TotalDays <= 1)
                    {
                        BildirimListesi.Add(new Bildirim
                        {
                            Mesaj = $"'{islem.Kitap.Ad}' adlı kitabın teslimine son 1 gün kaldı. Lütfen zamanında teslim ediniz.",
                            Turu = BildirimTuru.Hatirlatma,
                            Tarih = islem.TeslimTarihi.GetValueOrDefault()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Bildirimler oluşturulurken hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", "Bildirimler alınamadı.", "Tamam");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoBack() => await Shell.Current.GoToAsync("..");
    }
}