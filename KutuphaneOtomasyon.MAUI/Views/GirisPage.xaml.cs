using KutuphaneOtomasyon.MAUI.ViewModels;

namespace KutuphaneOtomasyon.MAUI.Views
{
    public partial class GirisPage : ContentPage
    {
        public GirisPage(GirisPageViewModel viewModel)
        {
            InitializeComponent();
          
            BindingContext = viewModel;
        }

    }
}