using KutuphaneOtomasyon.MAUI.ViewModels;
using System.Timers; 
using System.Diagnostics; 
namespace KutuphaneOtomasyon.MAUI.Views
{
    public partial class KitaplarPage : ContentPage
    {
        public KitaplarPage(KitaplarPageViewModel viewModel)
        {
            InitializeComponent();
            this.BindingContext = viewModel; 
            Debug.WriteLine("KitaplarPage Constructor çaðrýldý.");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            Debug.WriteLine("KitaplarPage OnAppearing çaðrýldý.");
  
            if (BindingContext is KitaplarPageViewModel viewModel)
            {
            
                await viewModel.LoadKitaplarCommand.ExecuteAsync(null);
            }
        }
    }
}