using KutuphaneOtomasyon.MAUI.ViewModels;

namespace KutuphaneOtomasyon.MAUI.Views;

public partial class OduncVermePage : ContentPage
{
    public OduncVermePage(OduncVermePageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}