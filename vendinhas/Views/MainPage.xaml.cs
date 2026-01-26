using Vendinhas.Data;
using Vendinhas.ViewModel;

namespace Vendinhas.Views
{
    public partial class MainPage : ContentPage
    {
        MainViewModel vmModel;
        public MainPage(MainViewModel vm)
        {
            InitializeComponent();
            vmModel = vm;
            BindingContext = vm;
        }

        protected override void OnAppearing()
        {
            
            base.OnAppearing();

            vmModel.CarregarListaProdutosVendidos();
        }
    }
}
