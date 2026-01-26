using Vendinhas.ViewModel;

namespace Vendinhas.Views;

public partial class AdicionarProdutoStockPage : ContentPage
{
	public AdicionarProdutoStockPage(AdicionarProdutoStockViewModel vm)
	{
		InitializeComponent();
		this.BindingContext = vm;
	}
}