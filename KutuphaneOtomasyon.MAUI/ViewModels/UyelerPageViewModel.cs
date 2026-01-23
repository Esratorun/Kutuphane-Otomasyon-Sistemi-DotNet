using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.Core.Models;
using KutuphaneOtomasyon.MAUI.Services;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using KutuphaneOtomasyon.MAUI.Views;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    public partial class UyelerPageViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;
        private CancellationTokenSource _searchCancellationTokenSource;

        [ObservableProperty]
        private ObservableCollection<Uye> uyeler;

        [ObservableProperty]
        private string searchText;

        [ObservableProperty]
        private bool isBusy;

        public UyelerPageViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
            Uyeler = new ObservableCollection<Uye>();
            SearchText = string.Empty;
            _searchCancellationTokenSource = new CancellationTokenSource();
        }

        [RelayCommand]
        public async Task LoadUyelerAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                Debug.WriteLine("Tüm üyeler yükleniyor...");
                var result = await _apiClient.GetUyelerAsync();
                Uyeler.Clear();
                foreach (var uye in result)
                {
                    Uyeler.Add(uye);
                }
                Debug.WriteLine($"Toplam {Uyeler.Count} üye yüklendi.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Üyeler yüklenirken hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", $"Üyeler yüklenirken bir sorun oluştu: {ex.Message}", "Tamam");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task SearchUyelerAsync()
        {
            _searchCancellationTokenSource?.Cancel();
            _searchCancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = _searchCancellationTokenSource.Token;

            if (IsBusy) return;

            IsBusy = true;
            try
            {
                await Task.Delay(500, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();

                Debug.WriteLine($"Üyeler aranıyor: '{SearchText}'");
                var result = await _apiClient.SearchUyelerAsync(SearchText);
                Uyeler.Clear();
                foreach (var uye in result)
                {
                    Uyeler.Add(uye);
                }
                Debug.WriteLine($"'{SearchText}' için {Uyeler.Count} üye bulundu.");
            }
            catch (OperationCanceledException)
            {
                Debug.WriteLine("Arama işlemi iptal edildi (daha yeni bir arama başlatıldı).");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Üyeler aranırken hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", $"Üyeler aranırken bir sorun oluştu: {ex.Message}", "Tamam");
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
        public async Task AddUye()
        {
            Debug.WriteLine("Yeni Üye Ekle komutu çalıştı. UyeDuzenleEkleModal açılıyor.");
            await Shell.Current.GoToAsync(nameof(UyeDuzenleEkleModal));
            await LoadUyelerAsync();
        }

        [RelayCommand]
        public async Task UpdateUye(Uye uye)
        {
            Debug.WriteLine($"Üye Güncelle komutu çalıştı: {uye.Ad}. UyeDuzenleEkleModal açılıyor.");
            await Shell.Current.GoToAsync($"{nameof(UyeDuzenleEkleModal)}?UyeId={uye.Id}");
            await LoadUyelerAsync();
        }

        [RelayCommand]
        public async Task DeleteUye(Uye uye)
        {
            bool answer = await Shell.Current.DisplayAlert("Onay", $"'{uye.Ad} {uye.Soyad}' adlı üyeyi silmek istediğinize emin misiniz?", "Evet", "Hayır");
            if (answer)
            {
                IsBusy = true;
                try
                {
                    bool success = await _apiClient.DeleteUyeAsync(uye.Id);
                    if (success)
                    {
                        Uyeler.Remove(uye);
                        await Shell.Current.DisplayAlert("Başarılı", "Üye başarıyla silindi.", "Tamam");
                    }
                    else
                    {
                        await Shell.Current.DisplayAlert("Hata", "Üye silinirken bir sorun oluştu.", "Tamam");
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Üye silinirken hata: {ex.Message}");
                    await Shell.Current.DisplayAlert("Hata", $"Üye silinirken bir hata oluştu: {ex.Message}", "Tamam");
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }
    }
}