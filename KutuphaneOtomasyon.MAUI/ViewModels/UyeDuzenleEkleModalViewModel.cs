using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.Core.Models;
using KutuphaneOtomasyon.MAUI.Services;
using Microsoft.Maui.Controls; 
using System; 
using System.Diagnostics;
using System.Text.RegularExpressions; 
using System.Threading.Tasks;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    // QueryProperty, modal açılırken URL'den UyeId'yi almak için kullanılır.
    [QueryProperty(nameof(UyeId), "UyeId")]
    public partial class UyeDuzenleEkleModalViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;

        [ObservableProperty]
        private int uyeId; 


        partial void OnUyeIdChanged(int value)
        {
            LoadUyeCommand.Execute(value);
        }

        [ObservableProperty]
        private Uye uye; // Eklenecek/güncellenecek üye

        [ObservableProperty]
        private string pageTitle; // Modal başlığı (Ekle/Güncelle)

        [ObservableProperty]
        private bool isBusy; // Yükleme/kaydetme durumu


        public UyeDuzenleEkleModalViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
            Uye = new Uye(); 
            PageTitle = "Yeni Üye Ekle"; 
        }

    
        [RelayCommand]
        public async Task LoadUye(int id)
        {
            if (IsBusy) return;

    
            if (id == 0)
            {
                Uye = new Uye();
                PageTitle = "Yeni Üye Ekle";
                return; 
            }

            IsBusy = true;
            try
            {
                Debug.WriteLine($"Üye ID {id} yükleniyor...");
                var fetchedUye = await _apiClient.GetUyeByIdAsync(id);
                if (fetchedUye != null)
                {
                    Uye = fetchedUye; 
                    PageTitle = "Üye Güncelle"; 
                    Debug.WriteLine($"Üye ID {id} başarıyla yüklendi: {Uye.Ad}");
                }
                else
                {
                    Debug.WriteLine($"Üye ID {id} bulunamadı.");
                    await Shell.Current.DisplayAlert("Hata", "Üye bulunamadı.", "Tamam");
                    await CloseModal(); 
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Üye yüklenirken hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", $"Üye yüklenirken bir sorun oluştu: {ex.Message}", "Tamam");
                await CloseModal(); 
            }
            finally
            {
                IsBusy = false; 
            }
        }

        
        [RelayCommand]
        public async Task SaveUye()
        {
            if (IsBusy) return;

       
            if (string.IsNullOrWhiteSpace(Uye.Ad) ||
                string.IsNullOrWhiteSpace(Uye.Soyad) ||
                string.IsNullOrWhiteSpace(Uye.Email) ||
                string.IsNullOrWhiteSpace(Uye.Telefon) ||
                string.IsNullOrWhiteSpace(Uye.Tc) ||
                (Uye.Id == 0 && string.IsNullOrWhiteSpace(Uye.Sifre)))
            {
                await Shell.Current.DisplayAlert("Hata", "Lütfen tüm zorunlu alanları doldurun.", "Tamam");
                return;
            }

     
            if (Uye.Tc.Length != 11 || !long.TryParse(Uye.Tc, out _))
            {
                await Shell.Current.DisplayAlert("Hata", "TC Kimlik Numarası 11 rakamdan oluşmalıdır.", "Tamam");
                return;
            }

            // E-posta formatı kontrolü 
            if (!Regex.IsMatch(Uye.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                await Shell.Current.DisplayAlert("Hata", "Lütfen geçerli bir e-posta adresi girin.", "Tamam");
                return;
            }

            IsBusy = true;
            try
            {
                bool success = false;
                if (Uye.Id == 0) 
                {
                    Debug.WriteLine("Yeni üye ekleniyor...");
                    var newUye = await _apiClient.AddUyeAsync(Uye); 
                    success = newUye != null && newUye.Id > 0; 
                    if (success)
                    {
                        await Shell.Current.DisplayAlert("Başarılı", "Yeni üye başarıyla eklendi.", "Tamam");
                    }
                }
                else // ID varsa, bu mevcut bir üyeyi güncelleme işlemidir.
                {
                    Debug.WriteLine($"Üye güncelleniyor: ID={Uye.Id}");
                    success = await _apiClient.UpdateUyeAsync(Uye); // API'ye güncelleme çağrısı.
                    if (success)
                    {
                        await Shell.Current.DisplayAlert("Başarılı", "Üye başarıyla güncellendi.", "Tamam");
                    }
                }

                if (success)
                {
                    await CloseModal();
                }
                else
                {
                    await Shell.Current.DisplayAlert("Hata", "İşlem tamamlanırken bir sorun oluştu.", "Tamam");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Kaydetme işlemi sırasında hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", $"Kaydetme işlemi sırasında bir sorun oluştu: {ex.Message}", "Tamam");
            }
            finally
            {
                IsBusy = false;
            }
        }

      
        [RelayCommand]
        public async Task CloseModal()
        {
            await Shell.Current.GoToAsync(".."); 
            Debug.WriteLine("Modal kapatıldı.");
        }
    }
}
