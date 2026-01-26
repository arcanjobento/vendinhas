using Vendinhas.ViewModel;
using Vendinhas.ViewModel.ProdutosViewModelFolder;

namespace Vendinhas.Views.ProdutosPageFolder;

public partial class EstoqueProdutoPage : ContentView
{

    public EstoqueProdutoPage(EstoqueViewModelFolder vm)
	{

		InitializeComponent();
		this.BindingContext = vm;
	}
}