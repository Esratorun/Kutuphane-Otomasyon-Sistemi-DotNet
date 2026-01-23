using KutuphaneOtomasyon.MAUI.ViewModels;
using Microsoft.Maui.Controls;

namespace KutuphaneOtomasyon.MAUI.Views
{
    public partial class PersonelDuzenleEkleModal : ContentPage
    {
        public PersonelDuzenleEkleModal(PersonelDuzenleEkleModalViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
