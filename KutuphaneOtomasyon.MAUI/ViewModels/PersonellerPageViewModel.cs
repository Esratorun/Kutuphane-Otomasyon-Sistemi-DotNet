using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.Core.Models;
using KutuphaneOtomasyon.MAUI.Services;
using KutuphaneOtomasyon.MAUI.Views;
using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    public partial class PersonellerPageViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;
        private CancellationTokenSource _searchCancellationTokenSource;

        [ObservableProperty]
        private ObservableCollection<Yonetim> personeller;

        [ObservableProperty]
        private string searchText;

        [ObservableProperty]
        private bool isBusy;

        public PersonellerPageViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
            Personeller = new ObservableCollection<Yonetim>();
            SearchText = string.Empty;
            _searchCancellationTokenSource = new CancellationTokenSource();
        }

        [RelayCommand]
        public async Task LoadPersonellerAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                Debug.WriteLine("Tüm personeller yükleniyor...");
                var result = await _apiClient.GetPersonellerAsync();
                Personeller.Clear();
                foreach (var personel in result)
                {
                    Personeller.Add(personel);
                }
                Debug.WriteLine($"Toplam {Personeller.Count} personel yüklendi.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Personeller yüklenirken hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", $"Personeller yüklenirken bir sorun oluştu: {ex.Message}", "Tamam");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task SearchPersonellerAsync()
        {
            _searchCancellationTokenSource?.Cancel();
            _searchCancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = _searchCancellationTokenSource.Token;

            IsBusy = true;
            try
            {
                await Task.Delay(500, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();

                Debug.WriteLine($"Personeller aranıyor: '{SearchText}'");
                var result = await _apiClient.SearchPersonellerAsync(SearchText);
                Personeller.Clear();
                foreach (var personel in result)
                {
                    Personeller.Add(personel);
                }
                Debug.WriteLine($"'{SearchText}' için {Personeller.Count} personel bulundu.");
            }
            catch (OperationCanceledException)
            {
                Debug.WriteLine("Arama işlemi iptal edildi (daha yeni bir arama başlatıldı).");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Personeller aranırken hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", $"Personeller aranırken bir sorun oluştu: {ex.Message}", "Tamam");
            }
            finally
            {
                if (!cancellationToken.IsCancellationRequested)
                {
                    IsBusy = false;
                }
            }
        }

        [RelayCommand]
        public async Task GeriDon()
        {
            await Shell.Current.GoToAsync("..");
            Debug.WriteLine("Geri Dön komutu çalıştı, bir önceki sayfaya yönlendirildi.");
        }

        [RelayCommand]
        public async Task AddPersonel()
        {
            Debug.WriteLine("Yeni Personel Ekle komutu çalıştı. PersonelDuzenleEkleModal açılıyor.");
            await Shell.Current.GoToAsync(nameof(PersonelDuzenleEkleModal));
            await LoadPersonellerAsync();
        }

        [RelayCommand]
        public async Task UpdatePersonel(Yonetim personel)
        {
            Debug.WriteLine($"Personel Güncelle komutu çalıştı: {personel.Ad}. PersonelDuzenleEkleModal açılıyor.");
            await Shell.Current.GoToAsync($"{nameof(PersonelDuzenleEkleModal)}?PersonelId={personel.Id}");
            await LoadPersonellerAsync();
        }

        [RelayCommand]
        public async Task DeletePersonel(Yonetim personel)
        {
            bool answer = await Shell.Current.DisplayAlert("Onay", $"'{personel.Ad} {personel.Soyad}' adlı personeli silmek istediğinize emin misiniz?", "Evet", "Hayır");
            if (answer)
            {
                IsBusy = true;
                try
                {
                    bool success = await _apiClient.DeletePersonelAsync(personel.Id);
                    if (success)
                    {
                        Personeller.Remove(personel);
                        await Shell.Current.DisplayAlert("Başarılı", "Personel başarıyla silindi.", "Tamam");
                    }
                    else
                    {
                        await Shell.Current.DisplayAlert("Hata", "Personel silinirken bir sorun oluştu.", "Tamam");
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Personel silinirken hata: {ex.Message}");
                    await Shell.Current.DisplayAlert("Hata", $"Personel silinirken bir hata oluştu: {ex.Message}", "Tamam");
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }
    }
}