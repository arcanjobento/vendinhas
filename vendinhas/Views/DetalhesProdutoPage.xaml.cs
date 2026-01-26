using Vendinhas.ViewModel;

namespace Vendinhas.Views;
public partial class DetalhesProdutoPage : ContentPage
{
    DetalhesProdutosViewModel vmMd;

    public DetalhesProdutoPage(DetalhesProdutosViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
		vmMd = vm;

	}
    protected override void OnAppearing()
    {
        vmMd.RecarregarDetalhes();
    }
}