using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.Core.Models; 
using KutuphaneOtomasyon.MAUI.Services;
using Microsoft.Maui.Controls; 
using System; 
using System.Diagnostics;
using System.Text.RegularExpressions; // Email doğrulama için ekledik
using System.Threading.Tasks;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{

    [QueryProperty(nameof(PersonelId), "PersonelId")]
    public partial class PersonelDuzenleEkleModalViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;

        [ObservableProperty]
        private int personelId;

  
        partial void OnPersonelIdChanged(int value)
        {
            if (value > 0)
            {
                LoadPersonelCommand.Execute(value);
                PageTitle = "Personel Güncelle";
            }
            else
            {
                Personel = new Yonetim { Rol = "PERSONEL" }; 
                PageTitle = "Yeni Personel Ekle";
            }
        }

        [ObservableProperty]
        private Yonetim personel;

        [ObservableProperty]
        private string pageTitle;

        [ObservableProperty]
        private bool isBusy;

        public PersonelDuzenleEkleModalViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
            Personel = new Yonetim { Rol = "PERSONEL" }; 
            PageTitle = "Yeni Personel Ekle";
        }

        [RelayCommand]
        public async Task LoadPersonel(int id)
        {
            if (IsBusy) return;


            if (id == 0)
            {
                Personel = new Yonetim { Rol = "PERSONEL" }; 
                PageTitle = "Yeni Personel Ekle";
                return;
            }

            IsBusy = true;
            try
            {
                Debug.WriteLine($"Personel ID {id} yükleniyor...");
                var fetchedPersonel = await _apiClient.GetPersonelByIdAsync(id);
                if (fetchedPersonel != null && fetchedPersonel.Rol == "PERSONEL") 
                {
                    Personel = fetchedPersonel;
                    PageTitle = "Personel Güncelle";
                    Debug.WriteLine($"Personel ID {id} başarıyla yüklendi: {Personel.Ad}");
                }
                else
                {
                    Debug.WriteLine($"Personel ID {id} bulunamadı veya rolü PERSONEL değil.");
                    await Shell.Current.DisplayAlert("Hata", "Personel bulunamadı veya yetkisiz erişim.", "Tamam");
                    await CloseModal();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Personel yüklenirken hata: {ex.Message}");
                await Shell.Current.DisplayAlert("Hata", $"Personel yüklenirken bir sorun oluştu: {ex.Message}", "Tamam");
                await CloseModal();
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task SavePersonel()
        {
            if (IsBusy) return;

            // Alanların boş olup olmadığını kontrol et.
            if (string.IsNullOrWhiteSpace(Personel.Ad) ||
                string.IsNullOrWhiteSpace(Personel.Soyad) ||
                string.IsNullOrWhiteSpace(Personel.Email) ||
                string.IsNullOrWhiteSpace(Personel.Telefon) ||
                string.IsNullOrWhiteSpace(Personel.Tc) ||
                (Personel.Id == 0 && string.IsNullOrWhiteSpace(Personel.Sifre)))
            {
                await Shell.Current.DisplayAlert("Hata", "Lütfen tüm zorunlu alanları doldurun.", "Tamam");
                return;
            }

            // TC Kimlik Numarası kontrolü (11 hane olmalı ve sadece rakam içermeli).
            if (Personel.Tc.Length != 11 || !long.TryParse(Personel.Tc, out _))
            {
                await Shell.Current.DisplayAlert("Hata", "TC Kimlik Numarası 11 rakamdan oluşmalıdır.", "Tamam");
                return;
            }

            // E-posta formatı kontrolü 
            if (!Regex.IsMatch(Personel.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                await Shell.Current.DisplayAlert("Hata", "Lütfen geçerli bir e-posta adresi girin.", "Tamam");
                return;
            }

            IsBusy = true;
            try
            {
                bool success = false;
                if (Personel.Id == 0) // ID 0 ise, bu yeni bir personel ekleme işlemidir.
                {
                    Debug.WriteLine("Yeni personel ekleniyor...");
                    Personel.Rol = "PERSONEL";
                    success = await _apiClient.AddPersonelAsync(Personel);
                    if (success)
                    {
                        await Shell.Current.DisplayAlert("Başarılı", "Yeni personel başarıyla eklendi.", "Tamam");
                    }
                }
                else 
                {
                    Debug.WriteLine($"Personel güncelleniyor: ID={Personel.Id}");
   
                    Personel.Rol = "PERSONEL";
                    success = await _apiClient.UpdatePersonelAsync(Personel.Id, Personel);
                    if (success)
                    {
                        await Shell.Current.DisplayAlert("Başarılı", "Personel başarıyla güncellendi.", "Tamam");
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
