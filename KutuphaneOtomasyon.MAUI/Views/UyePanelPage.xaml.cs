using KutuphaneOtomasyon.MAUI.ViewModels;

namespace KutuphaneOtomasyon.MAUI.Views;

public partial class UyePanelPage : ContentPage
{
    public UyePanelPage(UyePanelPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}