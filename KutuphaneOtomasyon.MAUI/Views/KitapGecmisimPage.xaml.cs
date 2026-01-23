using KutuphaneOtomasyon.MAUI.ViewModels;
namespace KutuphaneOtomasyon.MAUI.Views;

public partial class KitapGecmisimPage : ContentPage
{
    public KitapGecmisimPage(KitapGecmisimViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}