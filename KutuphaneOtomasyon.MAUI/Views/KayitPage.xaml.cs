using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using KutuphaneOtomasyon.Core.Models;
using KutuphaneOtomasyon.MAUI.Services; 
using Microsoft.Maui.Controls;

namespace KutuphaneOtomasyon.MAUI.Views
{
    public partial class KayitPage : ContentPage
    {

        private readonly KutuphaneApiClient _kutuphaneApiClient;

   
        public KayitPage(KutuphaneApiClient apiClient)
        {
            InitializeComponent();
            _kutuphaneApiClient = apiClient;
            Debug.WriteLine("KayitPage Constructor çaðrýldý.");
        }

        private async void OnGeriDonButtonClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync($"//{nameof(GirisPage)}");
        }

        private async void OnKayitOlButtonClicked(object sender, EventArgs e)
        {
            string ad = AdEntry.Text?.Trim();
            string soyad = SoyadEntry.Text?.Trim();
            string email = EmailEntry.Text?.Trim();
            string telefon = TelefonEntry.Text?.Trim();
            string tc = TcEntry.Text?.Trim();
            string sifre = SifreEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(telefon) || string.IsNullOrWhiteSpace(tc) || string.IsNullOrWhiteSpace(sifre))
            {
                await DisplayAlert("Hata", "Lütfen tüm zorunlu alanlarý doldurun.", "Tamam");
                return;
            }
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                await DisplayAlert("Hata", "Lütfen geçerli bir e-posta adresi giriniz.", "Tamam");
                return;
            }
            if (tc.Length != 11 || !long.TryParse(tc, out _))
            {
                await DisplayAlert("Hata", "TC Kimlik Numarasý 11 haneli ve sadece rakamlardan oluþmalýdýr.", "Tamam");
                return;
            }

            var yeniUye = new Uye
            {
                Ad = ad,
                Soyad = soyad,
                Email = email,
                Telefon = telefon,
                Tc = tc,
                Sifre = sifre
            };

            try
            {

                var olusturulanUye = await _kutuphaneApiClient.AddUyeAsync(yeniUye);

                if (olusturulanUye != null && olusturulanUye.Id > 0)
                {
                    await DisplayAlert("Kayýt Baþarýlý", "Hesabýnýz baþarýyla oluþturuldu!", "Tamam");
                    await Shell.Current.GoToAsync($"//{nameof(GirisPage)}");
                }
                else
                {
                    await DisplayAlert("Kayýt Baþarýsýz", "Kayýt iþlemi baþarýsýz oldu. Lütfen tekrar deneyiniz.", "Tamam");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"Kayýt iþlemi sýrasýnda beklenmeyen bir hata oluþtu: {ex.Message}", "Tamam");
            }
        }
    }
}