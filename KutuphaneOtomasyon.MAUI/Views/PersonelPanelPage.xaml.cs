using KutuphaneOtomasyon.MAUI.ViewModels;

namespace KutuphaneOtomasyon.MAUI.Views;

public partial class PersonelPanelPage : ContentPage
{
    public PersonelPanelPage(PersonelPanelPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}