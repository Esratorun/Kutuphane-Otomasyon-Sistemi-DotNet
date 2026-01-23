using KutuphaneOtomasyon.MAUI.ViewModels;

namespace KutuphaneOtomasyon.MAUI.Views;

public partial class OduncListesiPage : ContentPage
{
    public OduncListesiPage(OduncListesiPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}