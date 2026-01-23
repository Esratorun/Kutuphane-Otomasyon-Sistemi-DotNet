using KutuphaneOtomasyon.MAUI.ViewModels;
using Microsoft.Maui.Controls;

namespace KutuphaneOtomasyon.MAUI.Views
{
    public partial class PersonellerPage : ContentPage
    {
        public PersonellerPage(PersonellerPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
