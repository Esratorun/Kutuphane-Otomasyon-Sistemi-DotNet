using KutuphaneOtomasyon.MAUI.ViewModels;
namespace KutuphaneOtomasyon.MAUI.Views;

public partial class BildirimlerPage : ContentPage
{
    public BildirimlerPage(BildirimlerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}