using KutuphaneOtomasyon.MAUI.ViewModels;
namespace KutuphaneOtomasyon.MAUI.Views;

public partial class UyeKitapAramaPage : ContentPage
{
    public UyeKitapAramaPage(UyeKitapAramaViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}