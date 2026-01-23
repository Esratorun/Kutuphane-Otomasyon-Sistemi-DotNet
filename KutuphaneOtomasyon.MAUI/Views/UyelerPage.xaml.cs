using KutuphaneOtomasyon.MAUI.ViewModels;

namespace KutuphaneOtomasyon.MAUI.Views;

public partial class UyelerPage : ContentPage
{
   
    public UyelerPage(UyelerPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel; 
    }
}
