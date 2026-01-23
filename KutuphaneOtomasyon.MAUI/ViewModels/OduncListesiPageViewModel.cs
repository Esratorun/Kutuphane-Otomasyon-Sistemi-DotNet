using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.Core.Models;
using KutuphaneOtomasyon.MAUI.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Linq;
using System;
using System.Collections.Generic;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    public partial class OduncListesiPageViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;
        private List<OduncIslemi> _tumOduncIslemleri;

        [ObservableProperty]
        private ObservableCollection<OduncIslemi> goruntulenenOduncIslemleri;

        [ObservableProperty]
        private bool isBusy;


        [ObservableProperty]
        private string aramaMetni;


        private string _aktifFiltre = "Tümü";

        public OduncListesiPageViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
            _tumOduncIslemleri = new List<OduncIslemi>();
            GoruntulenenOduncIslemleri = new ObservableCollection<OduncIslemi>();
        }


        partial void OnAramaMetniChanged(string value)
        {
            ApplyFiltersAndSearch();
        }

        [RelayCommand]
        private async Task LoadOduncIslemleri()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                _tumOduncIslemleri.Clear();
                var islemler = await _apiClient.GetOduncIslemleriAsync();
                _tumOduncIslemleri.AddRange(islemler);

                ApplyFiltersAndSearch(); 

                Debug.WriteLine($"{_tumOduncIslemleri.Count} adet ödünç işlemi yüklendi.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ödünç işlemleri yüklenirken hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", "Ödünç listesi yüklenemedi.", "Tamam");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void Filtrele(string durum)
        {
            _aktifFiltre = durum;
            ApplyFiltersAndSearch(); // Arama ve filtrelemeyi uygula
        }

        // Hem filtre hem de aramayı uygulayan merkezi metot
        private void ApplyFiltersAndSearch()
        {
            IEnumerable<OduncIslemi> filtrelenmisListe = _tumOduncIslemleri;

            switch (_aktifFiltre)
            {
                case "Gecikmiş":
                    filtrelenmisListe = filtrelenmisListe.Where(o => o.Durum == TeslimDurumu.Gecikmis);
                    break;
                case "Teslim Edilmedi":
                    filtrelenmisListe = filtrelenmisListe.Where(o => o.Durum == TeslimDurumu.TeslimEdilmedi);
                    break;
                 
            }


            if (!string.IsNullOrWhiteSpace(AramaMetni))
            {
                string arama = AramaMetni.ToLowerInvariant();
                filtrelenmisListe = filtrelenmisListe.Where(o =>
                    (o.Kitap?.Ad?.ToLowerInvariant().Contains(arama) ?? false) ||
                    (o.Kitap?.Yazar?.ToLowerInvariant().Contains(arama) ?? false) ||
                    (o.Kitap?.ISBN?.ToLowerInvariant().Contains(arama) ?? false) ||
                    (o.Uye?.Ad?.ToLowerInvariant().Contains(arama) ?? false) ||
                    (o.Uye?.Soyad?.ToLowerInvariant().Contains(arama) ?? false) ||
                    (o.Uye?.Tc?.Contains(arama) ?? false) ||
                    (o.Uye?.Telefon?.Contains(arama) ?? false)
                );
            }

   
            GoruntulenenOduncIslemleri.Clear();
            foreach (var islem in filtrelenmisListe)
            {
                GoruntulenenOduncIslemleri.Add(islem);
            }
        }

        [RelayCommand]
        private async Task GeriAl(OduncIslemi islem)
        {
            if (islem == null) return;

            bool confirm = await Shell.Current.DisplayAlert("Onay", $"'{islem.Kitap.Ad}' adlı kitabı geri almak istediğinizden emin misiniz?", "Evet", "Hayır");
            if (!confirm) return;

            IsBusy = true;
            try
            {
                bool success = await _apiClient.GeriAlKitapAsync(islem.Id);
                if (success)
                {
                    await Shell.Current.DisplayAlert("Başarılı", "Kitap geri alındı ve stok güncellendi.", "Tamam");

                    _tumOduncIslemleri.Remove(islem);
                    GoruntulenenOduncIslemleri.Remove(islem);
                }
                else
                {
                    await Shell.Current.DisplayAlert("Hata", "İşlem sırasında bir hata oluştu.", "Tamam");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Hata", $"Beklenmeyen bir hata: {ex.Message}", "Tamam");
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