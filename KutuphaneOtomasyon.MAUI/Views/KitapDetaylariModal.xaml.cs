using Microsoft.Maui.Controls;
using KutuphaneOtomasyon.Core.Models; 
using System;
using System.Diagnostics;

namespace KutuphaneOtomasyon.MAUI.Views
{
    public partial class KitapDetaylariModal : ContentPage
    {
        public KitapDetaylariModal(Kitap kitap)
        {
            InitializeComponent();
            BindingContext = kitap; 

            KitapAdiLabel.Text = kitap.Ad;
            YazarLabel.Text = kitap.Yazar;
            TurLabel.Text = kitap.KitapTuru;
            YayineviLabel.Text = kitap.Yayinevi;
            ISBNLabel.Text = kitap.ISBN;
            SayfaSayisiLabel.Text = kitap.SayfaSayisi.ToString();
            BasimYiliLabel.Text = kitap.BasimYili.ToString();
            MevcutAdetLabel.Text = kitap.MevcutAdet.ToString();
            AciklamaLabel.Text = kitap.Aciklama;

            Debug.WriteLine($"KitapDetaylariModal için kitap detaylarý yüklendi: {kitap.Ad}");
        }

        private async void OnCloseButtonClicked(object sender, EventArgs e)
        {
            Debug.WriteLine("Kitap Detaylarý modalý kapatýlýyor.");
            await Shell.Current.Navigation.PopModalAsync(); 
        }
    }
}
