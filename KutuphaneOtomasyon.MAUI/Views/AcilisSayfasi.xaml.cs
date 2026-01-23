
using System.Diagnostics;

namespace KutuphaneOtomasyon.MAUI.Views
{
    public partial class AcilisSayfasi : ContentPage
    {
        public AcilisSayfasi()
        {
            InitializeComponent();
            Debug.WriteLine("AcilisSayfasi Constructor çaðrýldý.");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            Debug.WriteLine("AcilisSayfasi OnAppearing çaðrýldý. 5 saniye bekleniyor...");

            await Task.Delay(5000); // 5 saniye bekle

            Debug.WriteLine("5 saniye beklendi. Giriþ sayfasýna yönlendiriliyor...");

            // Giriþ sayfasýna (GirisPage) yönlendir
            await Shell.Current.GoToAsync($"//{nameof(GirisPage)}"); 
        }
    }
}
