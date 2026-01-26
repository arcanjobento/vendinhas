using Vendinhas.ViewModel;

namespace Vendinhas.Views.ProdutosPageFolder;

public partial class AdicionarProdutoPage : ContentPage
{
	public AdicionarProdutoPage(AdicionarProdutoViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}