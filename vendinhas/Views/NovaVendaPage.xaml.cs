using Vendinhas.ViewModel;

namespace Vendinhas.Views;

public partial class NovaVendaPage : ContentPage
{
	public NovaVendaPage(NovaVendaPageViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}