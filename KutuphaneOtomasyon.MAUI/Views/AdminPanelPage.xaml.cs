using KutuphaneOtomasyon.MAUI.ViewModels; 

namespace KutuphaneOtomasyon.MAUI.Views
{

    public partial class AdminPanelPage : ContentPage
    {
      
        public AdminPanelPage(AdminPanelPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel; 
        }

  
    }
}