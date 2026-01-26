using Vendinhas.ViewModel;

namespace Vendinhas.Views;

public partial class ListaProdutosPage : ContentPage
{
	public ListaProdutosPage(ListaProdutosViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}