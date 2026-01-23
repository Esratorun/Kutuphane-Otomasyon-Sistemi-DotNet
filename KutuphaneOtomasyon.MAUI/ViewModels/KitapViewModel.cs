using CommunityToolkit.Mvvm.ComponentModel;
using KutuphaneOtomasyon.Core.Models;

namespace KutuphaneOtomasyon.MAUI.ViewModels
{
    public partial class KitapViewModel : ObservableObject
    {
        public Kitap Kitap { get; }

        [ObservableProperty]
        private bool isFavorite; // Bu özellik, kitabın favori olup olmadığını tutar

        public KitapViewModel(Kitap kitap)
        {
            Kitap = kitap;
        }

        public int Id => Kitap.Id;
        public string Ad => Kitap.Ad;
        public string Yazar => Kitap.Yazar;
        public string Yayinevi => Kitap.Yayinevi;
    }
}