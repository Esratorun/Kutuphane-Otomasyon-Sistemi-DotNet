using KutuphaneOtomasyon.MAUI.ViewModels;
using Microsoft.Maui.Controls;

namespace KutuphaneOtomasyon.MAUI.Views
{
    public partial class UyeDuzenleEkleModal : ContentPage
    {
      
        public UyeDuzenleEkleModal(UyeDuzenleEkleModalViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel; 
        }
    }
}
