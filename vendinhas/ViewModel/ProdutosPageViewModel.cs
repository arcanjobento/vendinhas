using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using Vendinhas.Data;
using Vendinhas.ViewModel.ProdutosViewModelFolder;
using Vendinhas.Views;
using Vendinhas.Views.ProdutosPageFolder;
namespace Vendinhas.ViewModel
{
    public partial class ProdutosPageViewModel:ObservableObject
    {
        private readonly ProdutosContext _produtosContext;

        [ObservableProperty]
        ObservableCollection<Produtos> listaProdutos;

        [ObservableProperty]
        string textSearch;

        [ObservableProperty]
        Produtos selectedProdutos;



        [ObservableProperty]
        bool refreshing = true;

        [ObservableProperty]
        bool refreshingVisible = true;

        [ObservableProperty]
        bool ableToGo = false;

        public ProdutosPageViewModel(ProdutosContext produtosContext)
        {
            ListaProdutos = new();
            _produtosContext = produtosContext;

            Refreshing = false;

            RefreshingVisible = false;

            AbleToGo = true;
        }

        public void Recarregar()
        {
            CarregarProdutos();
        }

        [RelayCommand]
        async Task CarregarProdutos()
        {
            var produtos = await _produtosContext.ProdutosDb.AsNoTracking().ToListAsync();
            ListaProdutos.Clear();

            if (produtos.Count() == 0)
            {
                return;
            }

            foreach (var prod in produtos)
            {
                ListaProdutos.Add(prod);
            }

        }

        partial void OnSelectedProdutosChanged(Produtos? oldValue, Produtos newValue)
        {

            if (newValue != null)
            {
                GotoDetalhesProduto(newValue);
            }
        }

        [RelayCommand]
        public async void ProdutoSelecionado(Produtos produto)
        {

            
            if (produto != null)
                    GotoDetalhesProduto(produto);
        }

        partial void OnTextSearchChanged(string? oldValue, string newValue)
        {
            if (!string.IsNullOrWhiteSpace(newValue) || newValue != null)
            {
               
                PesquisarTextoDb(newValue);
            }
        }

        async void PesquisarTextoDb(string texto)
        {
            var produtos = await _produtosContext.ProdutosDb.Where(p => p.Name.ToLower().Contains(texto.Trim().ToLower())).ToListAsync();
            if(!produtos.Any())
            {
                CarregarProdutos();
                return;
            }
            ListaProdutos.Clear();

            foreach (var prod in produtos)
            {
                ListaProdutos.Add(prod);
            }

        }

        [RelayCommand]
        async Task GotoDetalhesProduto( Produtos produto)
        {
            if (produto == null)
                return;
            await Shell.Current.GoToAsync($"{nameof(DetalhesProdutoPage)}?id={produto.Id}");
            SelectedProdutos = null;
        }

        [RelayCommand]
        async Task GoToAddProduto()
        {
            await Shell.Current.GoToAsync(nameof(AdicionarProdutoPage));
        }


    }
}
