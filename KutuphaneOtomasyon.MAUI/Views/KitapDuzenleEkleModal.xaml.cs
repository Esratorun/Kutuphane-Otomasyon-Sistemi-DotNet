using Microsoft.Maui.Controls;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using KutuphaneOtomasyon.MAUI.Services;
using KutuphaneOtomasyon.Core.Models; 

namespace KutuphaneOtomasyon.MAUI.Views
{
    public partial class KitapDuzenleEkleModal : ContentPage
    {
        private readonly KutuphaneApiClient _kutuphaneApiClient;
        private Kitap _currentKitap; 
        private bool _isEditMode; 

        public KitapDuzenleEkleModal(KutuphaneApiClient kutuphaneApiClient, Kitap? kitapToEdit = null)
        {
            InitializeComponent();
            _kutuphaneApiClient = kutuphaneApiClient;

            if (kitapToEdit != null)
            {
                _currentKitap = kitapToEdit;
                _isEditMode = true;
                ModalTitleLabel.Text = "Kitap Düzenle";
                SaveButton.Text = "Güncelle";
                LoadKitapData();
                Debug.WriteLine($"KitapDuzenleEkleModal düzenleme modunda açýldý: {kitapToEdit.Ad}");
            }
            else
            {
                _currentKitap = new Kitap(); 
                _isEditMode = false;
                ModalTitleLabel.Text = "Yeni Kitap Ekle";
                SaveButton.Text = "Ekle";
                Debug.WriteLine("KitapDuzenleEkleModal ekleme modunda açýldý.");
            }
        }

        private void LoadKitapData()
        {
       
            AdEntry.Text = _currentKitap.Ad;
            YazarEntry.Text = _currentKitap.Yazar;
            KitapTuruPicker.SelectedItem = _currentKitap.KitapTuru;
            YayineviEntry.Text = _currentKitap.Yayinevi;
            ISBNEntry.Text = _currentKitap.ISBN;
            SayfaSayisiEntry.Text = _currentKitap.SayfaSayisi.ToString();
            BasimYiliEntry.Text = _currentKitap.BasimYili.ToString();
            MevcutAdetEntry.Text = _currentKitap.MevcutAdet.ToString();
            AciklamaEditor.Text = _currentKitap.Aciklama;
        }

        private async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            Debug.WriteLine("Kaydet/Ekle butonuna týklandý.");

         
            if (string.IsNullOrWhiteSpace(AdEntry.Text) ||
                string.IsNullOrWhiteSpace(YazarEntry.Text) ||
                KitapTuruPicker.SelectedItem == null ||
                string.IsNullOrWhiteSpace(YayineviEntry.Text))
            {
                await DisplayAlert("Hata", "Kitap Adý, Yazar, Tür ve Yayýnevi alanlarý zorunludur.", "Tamam");
                return;
            }

      
            _currentKitap.Ad = AdEntry.Text.Trim();
            _currentKitap.Yazar = YazarEntry.Text.Trim();
            _currentKitap.KitapTuru = KitapTuruPicker.SelectedItem?.ToString() ?? string.Empty;
            _currentKitap.Yayinevi = YayineviEntry.Text.Trim();
            _currentKitap.ISBN = ISBNEntry.Text?.Trim() ?? string.Empty; 
            _currentKitap.Aciklama = AciklamaEditor.Text?.Trim() ?? string.Empty; 

       
            _currentKitap.SayfaSayisi = int.TryParse(SayfaSayisiEntry.Text, out int sayfaSayisi) ? sayfaSayisi : 0;
            _currentKitap.BasimYili = int.TryParse(BasimYiliEntry.Text, out int basimYili) ? basimYili : 0;
            _currentKitap.MevcutAdet = int.TryParse(MevcutAdetEntry.Text, out int mevcutAdet) ? mevcutAdet : 0;

            bool success = false;
            try
            {
                if (_isEditMode)
                {
                    Debug.WriteLine($"Kitap güncelleniyor: ID={_currentKitap.Id}, Ad={_currentKitap.Ad}");
                    success = await _kutuphaneApiClient.UpdateKitapAsync(_currentKitap.Id, _currentKitap);
                    if (success)
                    {
                        await DisplayAlert("Baþarýlý", "Kitap baþarýyla güncellendi.", "Tamam");
                        Debug.WriteLine($"Kitap ID {_currentKitap.Id} baþarýyla güncellendi.");
                    }
                    else
                    {
                        await DisplayAlert("Hata", "Kitap güncellenirken bir sorun oluþtu.", "Tamam");
                        Debug.WriteLine($"Kitap ID {_currentKitap.Id} güncellenirken hata oluþtu.");
                    }
                }
                else
                {
                    Debug.WriteLine($"Yeni kitap ekleniyor: Ad={_currentKitap.Ad}");
                    success = await _kutuphaneApiClient.AddKitapAsync(_currentKitap);
                    if (success)
                    {
                        await DisplayAlert("Baþarýlý", "Yeni kitap baþarýyla eklendi.", "Tamam");
                        Debug.WriteLine($"Yeni kitap '{_currentKitap.Ad}' baþarýyla eklendi.");
                    }
                    else
                    {
                        await DisplayAlert("Hata", "Yeni kitap eklenirken bir sorun oluþtu.", "Tamam");
                        Debug.WriteLine($"Yeni kitap '{_currentKitap.Ad}' eklenirken hata oluþtu.");
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"Ýþlem sýrasýnda beklenmeyen bir hata oluþtu: {ex.Message}", "Tamam");
                Debug.WriteLine($"Kaydetme/Ekleme hatasý: {ex.Message}");
            }

            if (success)
            {
                await Shell.Current.Navigation.PopModalAsync(); 
            }
        }

        private async void OnCloseButtonClicked(object sender, EventArgs e)
        {
            Debug.WriteLine("Kitap Düzenle/Ekle modalý kapatýlýyor.");
            await Shell.Current.Navigation.PopModalAsync(); 
        }
    }
}
