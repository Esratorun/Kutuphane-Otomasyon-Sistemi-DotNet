using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.Core.Models;
using KutuphaneOtomasyon.MAUI.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    public partial class OduncVermePageViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;
        private System.Timers.Timer _kitapDebounceTimer;
        private System.Timers.Timer _uyeDebounceTimer;

        [ObservableProperty] ObservableCollection<Kitap> kitaplar;
        [ObservableProperty] ObservableCollection<Uye> uyeler;

        [ObservableProperty] Kitap seciliKitap;
        [ObservableProperty] Uye seciliUye;

        [ObservableProperty] string kitapAramaMetni;
        [ObservableProperty] string uyeAramaMetni;

        [ObservableProperty] DateTime oduncTarihi = DateTime.Now;

        [ObservableProperty] bool isBusy;

        public OduncVermePageViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
            Kitaplar = new ObservableCollection<Kitap>();
            Uyeler = new ObservableCollection<Uye>();

            _kitapDebounceTimer = new System.Timers.Timer(500) { AutoReset = false };
            _kitapDebounceTimer.Elapsed += async (s, e) => await SearchKitaplar();

            _uyeDebounceTimer = new System.Timers.Timer(500) { AutoReset = false };
            _uyeDebounceTimer.Elapsed += async (s, e) => await SearchUyeler();
        }

        partial void OnKitapAramaMetniChanged(string value)
        {
            _kitapDebounceTimer.Stop();
            _kitapDebounceTimer.Start();
        }

        partial void OnUyeAramaMetniChanged(string value)
        {
            _uyeDebounceTimer.Stop();
            _uyeDebounceTimer.Start();
        }

        [RelayCommand]
        private async Task LoadData()
        {
            IsBusy = true;
            await SearchKitaplar();
            await SearchUyeler();
            IsBusy = false;
        }

        private async Task SearchKitaplar()
        {
            var result = await _apiClient.SearchKitaplarAsync(KitapAramaMetni);
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Kitaplar.Clear();
                foreach (var kitap in result.Where(k => k.MevcutAdet > 0))
                {
                    Kitaplar.Add(kitap);
                }
            });
        }

        private async Task SearchUyeler()
        {
            var result = await _apiClient.SearchUyelerAsync(UyeAramaMetni);
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Uyeler.Clear();
                foreach (var uye in result)
                {
                    Uyeler.Add(uye);
                }
            });
        }

        [RelayCommand]
        private async Task OduncVer()
        {
            if (SeciliKitap == null)
            {
                await Shell.Current.DisplayAlert("Hata", "Lütfen bir kitap seçin.", "Tamam");
                return;
            }
            if (SeciliUye == null)
            {
                await Shell.Current.DisplayAlert("Hata", "Lütfen bir üye seçin.", "Tamam");
                return;
            }

            bool confirm = await Shell.Current.DisplayAlert("Onay",
                $"'{SeciliKitap.Ad}' adlı kitabı '{SeciliUye.Ad} {SeciliUye.Soyad}' adlı üyeye ödünç vermek istediğinizden emin misiniz?",
                "Evet", "Hayır");

            if (!confirm) return;

            IsBusy = true;
            try
            {
                var yeniIslem = new OduncIslemi
                {
                    KitapId = SeciliKitap.Id,
                    UyeId = SeciliUye.Id,
                    AlisTarihi = OduncTarihi,
                    TeslimTarihi = OduncTarihi.AddDays(15),
                    Durum = TeslimDurumu.TeslimEdilmedi
                };

      
                var eklenenIslem = await _apiClient.AddOduncIslemiAsync(yeniIslem);

                if (eklenenIslem != null)
                {
                    // --- STOK GÜNCELLEME ---
                    SeciliKitap.MevcutAdet--;
                    await _apiClient.UpdateKitapAsync(SeciliKitap.Id, SeciliKitap);

                    await Shell.Current.DisplayAlert("Başarılı", "Kitap başarıyla ödünç verildi.", "Tamam");

                    await SearchKitaplar();
                    SeciliKitap = null;
                    SeciliUye = null;
                }
                else
                {
                    await Shell.Current.DisplayAlert("Hata", "Ödünç verme işlemi sırasında bir sorun oluştu.", "Tamam");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Hata", $"Beklenmeyen bir hata oluştu: {ex.Message}", "Tamam");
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