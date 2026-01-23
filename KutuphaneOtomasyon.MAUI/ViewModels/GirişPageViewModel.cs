using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KutuphaneOtomasyon.MAUI.Services;
using KutuphaneOtomasyon.MAUI.Views;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    public partial class GirisPageViewModel : ObservableObject
    {
        private readonly KutuphaneApiClient _apiClient;

        [ObservableProperty]
        private string tc;

        [ObservableProperty]
        private string sifre;

        [ObservableProperty]
        private string seciliKullaniciTuru = "ÜYE";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        private bool isBusy;
        public bool IsNotBusy => !IsBusy;

        public GirisPageViewModel(KutuphaneApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [RelayCommand]
        private void SetKullaniciTuru(string tur)
        {
            if (string.IsNullOrEmpty(tur)) return;
            SeciliKullaniciTuru = tur;
        }

        [RelayCommand]
        private async Task GirisYap()
        {
            if (IsBusy) return;
            if (string.IsNullOrWhiteSpace(Tc) || string.IsNullOrWhiteSpace(Sifre))
            {
                await Shell.Current.DisplayAlert("Hata", "TC Kimlik Numarası ve Şifre boş bırakılamaz.", "Tamam");
                return;
            }

            IsBusy = true;
            try
            {
                bool loginSuccess = false;
                string redirectPage = string.Empty;

                if (SeciliKullaniciTuru == "YÖNETİCİ")
                {
                    loginSuccess = await _apiClient.LoginYoneticiAsync(Tc, Sifre);
                    if (loginSuccess) redirectPage = $"///{nameof(AdminPanelPage)}?tc={Tc}";
                }
                else if (SeciliKullaniciTuru == "ÜYE")
                {
                    loginSuccess = await _apiClient.LoginUyeAsync(Tc, Sifre);
                    if (loginSuccess) redirectPage = $"///{nameof(UyePanelPage)}?tc={Tc}";
                }
                else if (SeciliKullaniciTuru == "PERSONEL")
                {
                    loginSuccess = await _apiClient.LoginYoneticiAsync(Tc, Sifre);
                    if (loginSuccess) redirectPage = $"///{nameof(PersonelPanelPage)}?tc={Tc}";
                }

                if (loginSuccess && !string.IsNullOrEmpty(redirectPage))
                {
                    await Shell.Current.GoToAsync(redirectPage);
 
                    Tc = string.Empty;
                    Sifre = string.Empty;
                }
                else
                {
                    await Shell.Current.DisplayAlert("Giriş Başarısız", "Geçersiz TC Kimlik Numarası, Şifre veya Kullanıcı Rolü.", "Tamam");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Hata", $"Giriş işlemi sırasında beklenmeyen bir hata oluştu: {ex.Message}", "Tamam");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToKayitPage()
        {
            if (IsBusy) return;
            await Shell.Current.GoToAsync($"//{nameof(KayitPage)}");
        }
    }
}