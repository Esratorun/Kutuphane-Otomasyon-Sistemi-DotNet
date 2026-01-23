using KutuphaneOtomasyon.MAUI.ViewModels;
namespace KutuphaneOtomasyon.MAUI.Views;
public partial class OduncKitaplarimPage : ContentPage
{
    public OduncKitaplarimPage(OduncKitaplarimViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}