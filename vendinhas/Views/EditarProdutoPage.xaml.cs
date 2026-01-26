using Vendinhas.ViewModel;

namespace Vendinhas.Views;

public partial class EditarProdutoPage : ContentPage
{
	public EditarProdutoPage(EditarProdutosViewModel vm)
	{
		InitializeComponent();

		BindingContext = vm;
	}
}