using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.MAUI.Services;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    public partial class UyeKitapAramaViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;
        private List<KitapViewModel> _tumKitaplar = new(); // Tüm kitapları tutan liste
        private HashSet<int> _favoriKitapIdleri = new(); 

        public ObservableCollection<KitapViewModel> GorunenKitaplar { get; } = new();

        [ObservableProperty]
        private string aramaMetni;

        [ObservableProperty]
        private bool sadeceFavorileriGoster;

        [ObservableProperty]
        private bool isBusy;

        public UyeKitapAramaViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
            LoadFavoriler();
        }

        // Sayfa her açıldığında kitapları yükleyecek
        [RelayCommand]
        private async Task LoadKitaplarAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                var kitaplar = await _apiClient.GetKitaplarAsync();
                _tumKitaplar.Clear();

                foreach (var kitap in kitaplar)
                {
                   
                    var kitapVM = new KitapViewModel(kitap)
                    {
                        IsFavorite = _favoriKitapIdleri.Contains(kitap.Id)
                    };
                    _tumKitaplar.Add(kitapVM);
                }
                FiltreleVeGoster();
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine($"Kitaplar yüklenirken hata: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

         partial void OnAramaMetniChanged(string value) => FiltreleVeGoster();
        partial void OnSadeceFavorileriGosterChanged(bool value) => FiltreleVeGoster();

        private void FiltreleVeGoster()
        {
            var filtrelenmisListe = _tumKitaplar.AsEnumerable();

            if (SadeceFavorileriGoster)
            {
                filtrelenmisListe = filtrelenmisListe.Where(k => k.IsFavorite);

                if (!string.IsNullOrWhiteSpace(AramaMetni))
                {
                    var arama = AramaMetni.ToLowerInvariant();
                    filtrelenmisListe = filtrelenmisListe.Where(k =>
                        k.Ad.ToLowerInvariant().Contains(arama) ||
                        k.Yazar.ToLowerInvariant().Contains(arama) ||
                        k.Yayinevi.ToLowerInvariant().Contains(arama));
                }


                GorunenKitaplar.Clear();
                foreach (var kitap in filtrelenmisListe)
                {
                    GorunenKitaplar.Add(kitap);
                }
            }
}

        [RelayCommand]
        private void FavoriToggle(KitapViewModel kitapVM)
        {
            if (kitapVM == null) return;

            kitapVM.IsFavorite = !kitapVM.IsFavorite;

            if (kitapVM.IsFavorite)
            {
                _favoriKitapIdleri.Add(kitapVM.Id);
            }
            else
            {
                _favoriKitapIdleri.Remove(kitapVM.Id);
            }
            SaveFavoriler();
        }
        private void SaveFavoriler()
        {
            var favoriListesiJson = JsonSerializer.Serialize(_favoriKitapIdleri);
            Preferences.Set("favori_kitaplar", favoriListesiJson);
        }


        private void LoadFavoriler()
        {
            var favoriListesiJson = Preferences.Get("favori_kitaplar", string.Empty);
            if (!string.IsNullOrEmpty(favoriListesiJson))
            {
                var idler = JsonSerializer.Deserialize<HashSet<int>>(favoriListesiJson);
                if (idler != null)
                {
                    _favoriKitapIdleri = idler;
                }
            }
        }

        [RelayCommand]
        private async Task GoBack() => await Shell.Current.GoToAsync("..");
    }
}