using Vendinhas.ViewModel;

namespace Vendinhas.Views;

public partial class RelatoriosPage : ContentPage
{
	public RelatoriosPage( RelatorioPageViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}