using Vendinhas.ViewModel;

namespace Vendinhas.Views;

public partial class NovaVendaPage : ContentPage
{
    NovaVendaPageViewModel vmI;
    public NovaVendaPage(NovaVendaPageViewModel vm)
	{

        InitializeComponent();
		BindingContext = vm;
        vmI = vm;

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();


        vmI.RecarregarLista();

    }
}