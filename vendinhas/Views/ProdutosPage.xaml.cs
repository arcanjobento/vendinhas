using Vendinhas.ViewModel;

namespace Vendinhas.Views;

public partial class ProdutosPage : ContentPage
{
	ProdutosPageViewModel vmBinded;

    public ProdutosPage(ProdutosPageViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
        vmBinded = vm;

    }

    protected override void OnAppearing()
    {
        vmBinded.Recarregar();
    }
    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (BindingContext is ProdutosPageViewModel vm)
            vm.ProdutoSelecionadoCommand.Execute(e);
    }
}