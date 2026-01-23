using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.Core.Models; 
using KutuphaneOtomasyon.MAUI.Services;
using KutuphaneOtomasyon.MAUI.Views; 
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Timers; 
using System.Threading.Tasks; 

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    public partial class KitaplarPageViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _kutuphaneApiClient;
        private System.Timers.Timer _debounceTimer;

        [ObservableProperty]
        private ObservableCollection<Kitap> _tumKitaplar; // Tüm kitapları tutar

        [ObservableProperty]
        private ObservableCollection<Kitap> _filtrelenmisKitaplar; // UI'da gösterilen kitaplar

        [ObservableProperty]
        private string _aramaMetni = string.Empty; 

        [ObservableProperty]
        private bool _isLoading; 

        public KitaplarPageViewModel(KutuphaneApiClient kutuphaneApiClient)
        {
            _kutuphaneApiClient = kutuphaneApiClient;
            TumKitaplar = new ObservableCollection<Kitap>();
            FiltrelenmisKitaplar = new ObservableCollection<Kitap>();

            _debounceTimer = new System.Timers.Timer(500); // 500ms bekleme süresi
            _debounceTimer.AutoReset = false; 

            _debounceTimer.Elapsed += async (sender, e) =>
            {
            
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    Debug.WriteLine($"Debounce Timer Elapsed. Arama Metni: '{AramaMetni}'");
                   
                    if (string.IsNullOrWhiteSpace(AramaMetni))
                    {
                        FiltrelenmisKitaplar.Clear();
                        foreach (var kitap in TumKitaplar)
                        {
                            FiltrelenmisKitaplar.Add(kitap);
                        }
                        Debug.WriteLine("Debounce Timer: Arama metni boş, TumKitaplar gösteriliyor.");
                    }
                    else
                    {
                        await PerformSearchAsync();
                    }
                });
            };

        
            LoadKitaplarCommand = new AsyncRelayCommand(LoadKitaplarAsync);
            PerformSearchCommand = new AsyncRelayCommand(async () =>
            {
                _debounceTimer.Stop(); 
                // Arama butonuna basıldığında her zaman API üzerinden arama yap
                await PerformSearchAsync(); // Anında arama yap
            });

            SortKitaplarAZCommand = new AsyncRelayCommand(SortKitaplarAZAsync);
            SortKitaplarZACommand = new AsyncRelayCommand(SortKitaplarZAAsync);
            GoToNewKitapPageCommand = new AsyncRelayCommand(GoToNewKitapPageAsync);
            GoToKitapDetaylariCommand = new AsyncRelayCommand<Kitap>(GoToKitapDetaylariAsync);
            EditKitapCommand = new AsyncRelayCommand<Kitap>(EditKitapAsync);
            DeleteKitapCommand = new AsyncRelayCommand<Kitap>(DeleteKitapAsync);
            GoToAdminPanelCommand = new AsyncRelayCommand(GoToAdminPanelAsync); 
            GoToUyelerPageCommand = new AsyncRelayCommand(GoToUyelerPageAsync);
            GoToPersonellerPageCommand = new AsyncRelayCommand(GoToPersonellerPageAsync);
            LogoutCommand = new AsyncRelayCommand(LogoutAsync);
        }

     
        public IAsyncRelayCommand LoadKitaplarCommand { get; }
        public IAsyncRelayCommand PerformSearchCommand { get; }
        public IAsyncRelayCommand SortKitaplarAZCommand { get; }
        public IAsyncRelayCommand SortKitaplarZACommand { get; }
        public IAsyncRelayCommand GoToNewKitapPageCommand { get; }
        public IAsyncRelayCommand<Kitap> GoToKitapDetaylariCommand { get; }
        public IAsyncRelayCommand<Kitap> EditKitapCommand { get; }
        public IAsyncRelayCommand<Kitap> DeleteKitapCommand { get; }
        public IAsyncRelayCommand GoToAdminPanelCommand { get; } 
        public IAsyncRelayCommand GoToUyelerPageCommand { get; }
        public IAsyncRelayCommand GoToPersonellerPageCommand { get; }
        public IAsyncRelayCommand LogoutCommand { get; }


       
        private async Task LoadKitaplarAsync()
        {
            IsLoading = true;
            try
            {
                var kitaplar = await _kutuphaneApiClient.GetKitaplarAsync(); 
                TumKitaplar.Clear();
                FiltrelenmisKitaplar.Clear(); 

                if (kitaplar != null && kitaplar.Any())
                {
                    foreach (var kitap in kitaplar)
                    {
                        TumKitaplar.Add(kitap);
                        FiltrelenmisKitaplar.Add(kitap); 
                    }
                    Debug.WriteLine($"Toplam {TumKitaplar.Count} kitap yüklendi.");
                }
                else
                {
                    Debug.WriteLine("Hiç kitap bulunamadı.");
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kitap yükleme hatası: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Hata", $"Kitaplar yüklenirken bir hata oluştu: {ex.Message}", "Tamam");
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Arama işlemini yapar (API'ye istek gönderir)
        private async Task PerformSearchAsync()
        {
            IsLoading = true;
            try
            {
                Debug.WriteLine($"PerformSearchAsync: '{AramaMetni}' için API'ye arama isteği gönderiliyor.");

                // API'den arama sonuçlarını al.
                var searchResults = await _kutuphaneApiClient.SearchKitaplarAsync(AramaMetni);

                FiltrelenmisKitaplar.Clear(); // Önceki listeyi temizle

                if (searchResults != null && searchResults.Any())
                {
                    foreach (var kitap in searchResults)
                    {
                        FiltrelenmisKitaplar.Add(kitap);
                    }
                    Debug.WriteLine($"'{AramaMetni}' için {FiltrelenmisKitaplar.Count} sonuç bulundu.");
                }
                else
                {
                    Debug.WriteLine($"'{AramaMetni}' için sonuç bulunamadı.");
 
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PerformSearchAsync - Arama hatası: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Hata", $"Arama yapılırken bir hata oluştu: {ex.Message}", "Tamam");
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Kitapları A-Z sıralar
        private Task SortKitaplarAZAsync()
        {
            var sortedList = FiltrelenmisKitaplar.OrderBy(k => k.Ad).ToList();
            FiltrelenmisKitaplar.Clear();
            foreach (var kitap in sortedList)
            {
                FiltrelenmisKitaplar.Add(kitap);
            }
            Debug.WriteLine("Kitaplar A-Z sıralandı.");
            return Task.CompletedTask;
        }

        // Kitapları Z-A sıralar
        private Task SortKitaplarZAAsync()
        {
            var sortedList = FiltrelenmisKitaplar.OrderByDescending(k => k.Ad).ToList();
            FiltrelenmisKitaplar.Clear();
            foreach (var kitap in sortedList)
            {
                FiltrelenmisKitaplar.Add(kitap);
            }
            Debug.WriteLine("Kitaplar Z-A sıralandı.");
            return Task.CompletedTask;
        }

        // Yeni kitap ekleme sayfasına gider
        private async Task GoToNewKitapPageAsync()
        {
            Debug.WriteLine("Yeni Kitap ekleme sayfasına yönlendiriliyor.");
            var addModal = new KitapDuzenleEkleModal(_kutuphaneApiClient, null); 
            await Shell.Current.Navigation.PushModalAsync(addModal);
            await LoadKitaplarAsync(); // Modal kapandındalisteyi yenile
        }

        // Kitap detayları sayfasına gider
        private async Task GoToKitapDetaylariAsync(Kitap kitap)
        {
            if (kitap == null) return;
            Debug.WriteLine($"Kitap detayları sayfasına yönlendiriliyor: {kitap.Ad} (ID: {kitap.Id})");
            await Shell.Current.Navigation.PushModalAsync(new KitapDetaylariModal(kitap));
        }

        // Kitap düzenleme sayfasına gider
        private async Task EditKitapAsync(Kitap kitap)
        {
            if (kitap == null) return;
            Debug.WriteLine($"Kitap düzenleme sayfasına yönlendiriliyor: {kitap.Ad} (ID: {kitap.Id})");
            var editModal = new KitapDuzenleEkleModal(_kutuphaneApiClient, kitap); // Var olan kitabı düzenle
            await Shell.Current.Navigation.PushModalAsync(editModal);
            await LoadKitaplarAsync(); // Modal kapandığında listeyi yenile
        }

        // Kitabı silme işlemi
        private async Task DeleteKitapAsync(Kitap kitap)
        {
            if (kitap == null) return;

            Debug.WriteLine($"Silme işlemi başlatılıyor. Kitap ID: {kitap.Id}");
            bool confirm = await Application.Current.MainPage.DisplayAlert("Kitabı Sil", $"'{kitap.Ad}' adlı kitabı silmek istediğinizden emin misiniz?", "Evet", "Hayır");
            if (confirm)
            {
                IsLoading = true;
                try
                {
                    bool success = await _kutuphaneApiClient.DeleteKitapAsync(kitap.Id);
                    if (success)
                    {
                        await Application.Current.MainPage.DisplayAlert("Başarılı", "Kitap başarıyla silindi.", "Tamam");
                        Debug.WriteLine($"Kitap ID {kitap.Id} başarıyla silindi.");
                        // Listeden kaldır ve UI'ı güncelle
                        TumKitaplar.Remove(kitap);
                        FiltrelenmisKitaplar.Remove(kitap); // Hem ana listeden hem de görüntülenen listeden kaldır
                    }
                    else
                    {
                        await Application.Current.MainPage.DisplayAlert("Hata", "Kitap silinirken bir sorun oluştu.", "Tamam");
                        Debug.WriteLine($"Kitap ID {kitap.Id} silinirken hata oluştu.");
                    }
                }
                catch (Exception ex)
                {
                    await Application.Current.MainPage.DisplayAlert("Hata", $"Kitap silinirken beklenmeyen bir hata oluştu: {ex.Message}", "Tamam");
                    Debug.WriteLine($"Kitap silme hatası: {ex.Message}");
                }
                finally
                {
                    IsLoading = false;
                }
            }
            else
            {
                Debug.WriteLine("Kitap silme işlemi iptal edildi.");
            }
        }

        // Admin Paneli'ne yönlendirme 
        private async Task GoToAdminPanelAsync()
        {
            Debug.WriteLine("Yönetim Paneli sayfasına yönlendiriliyor.");

            await Shell.Current.GoToAsync($"//{nameof(AdminPanelPage)}"); 
        }

        // Üyeler sayfasına yönlendirme 
        private async Task GoToUyelerPageAsync()
        {
            Debug.WriteLine("Üyeler sayfasına yönlendiriliyor.");

            await Application.Current.MainPage.DisplayAlert("Bilgi", "Üyeler sayfası henüz entegre edilmedi.", "Tamam");
        }

        // Personeller sayfasına yönlendirme 
        private async Task GoToPersonellerPageAsync()
        {
            Debug.WriteLine("Personeller sayfasına yönlendiriliyor.");
            await Application.Current.MainPage.DisplayAlert("Bilgi", "Personeller sayfası henüz entegre edilmedi.", "Tamam");
        }

        // Çıkış yapma işlemi
        private async Task LogoutAsync()
        {
            Debug.WriteLine("Çıkış yapılıyor.");
            await Shell.Current.GoToAsync($"//{nameof(GirisPage)}");
        }

        // Arama metni değiştiğinde otomatik olarak arama yapma
        partial void OnAramaMetniChanged(string value)
        {
            Debug.WriteLine($"OnAramaMetniChanged: Arama metni değişti: '{value}'");

            _debounceTimer.Stop();

            if (!string.IsNullOrWhiteSpace(value))
            {

                _debounceTimer.Start();
            }
            else
            {
                FiltrelenmisKitaplar.Clear();
                foreach (var kitap in TumKitaplar)
                {
                    FiltrelenmisKitaplar.Add(kitap);
                }
                Debug.WriteLine("OnAramaMetniChanged: Arama metni temizlendi, tüm kitaplar TumKitaplar'dan gösteriliyor.");
            }
        }
    }
}