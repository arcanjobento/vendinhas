using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using Vendinhas.Data;
using Vendinhas.Model;
using Vendinhas.Model.ModelView;
using Vendinhas.Views;


namespace Vendinhas.ViewModel
{
    public partial class NovaVendaPageViewModel:ObservableObject
    {
        private readonly ProdutosContext _produtosContext;

        [ObservableProperty]
        ObservableCollection<ProdutosModel> listaProdutosCarrossel;

        [ObservableProperty]
        List<Produtos> listaProdutosTake;

        [ObservableProperty]
        ProdutosModel produtoSelected;

        [ObservableProperty]
        ProdutosModel produtoSelectedProduto;

        [ObservableProperty]
        string textSearch;
        [ObservableProperty]
        string? nomeProduto;

        [ObservableProperty]
        int textquantidade = 1;

        [ObservableProperty]
        decimal textValor;

        public NovaVendaPageViewModel(ProdutosContext produtosContext)
        {
            _produtosContext = produtosContext;
            ListaProdutosCarrossel = new();
            RecarregarLista();

        }

        public async void RecarregarLista()
        {
            await CarregarLista();
        }

        public async Task CarregarLista()
        {
            var ListProdutos = await _produtosContext.ProdutosDbCompras.GroupBy(c => c.PrdodutosId)
                    .Select(g => new ProdutosModel
                    {
                        Id = g.Key,
                        Name = g.First().Produto!.Name,
                        Foto = g.First().Produto!.Foto,
                        TotalValor = g.Sum(c => c.Valor),
                        ValorVenda = g.First().Valor,
                        TotalQuantidade = g.Sum(c => c.Quantidade),
                        TotalValorUnitario = g.Sum(c => c.ValorUnitario)
                    }).ToListAsync();
            ListaProdutosCarrossel = new();

            if (ListProdutos is null)
                return;


            foreach (var elem in ListProdutos)
            {

                if (ListaProdutosCarrossel.Count == 0)
                {
                    ProdutoSelected = elem;

                }
                ListaProdutosCarrossel.Add(elem);
            }

        }

        partial void OnTextSearchChanged(string? oldValue, string newValue)
        {
            if (newValue != null)
            {
                SearchProdutos(newValue);
            }
            else
            {
                RecarregarLista();
            }
        }

        [RelayCommand]
        async Task SearchProdutos(string prosutoSearched)
        {
            if (prosutoSearched == null || string.IsNullOrWhiteSpace(prosutoSearched))
            {
                RecarregarLista();
                return;
            }

            var ListProdutos = await _produtosContext.ProdutosDbCompras.Include(c => c.Produto)
                .Where(c => c.Produto != null && c.Produto.Name.ToLower().Contains(prosutoSearched.ToLower())).
                GroupBy(c => c.PrdodutosId)
                .Select(g => new ProdutosModel
                {
                    Id = g.Key,
                    Name = g.First().Produto!.Name,
                    Foto = g.First().Produto!.Foto,
                    TotalValor = g.Sum(c => c.Valor),
                    ValorVenda = g.First().Valor,
                    TotalQuantidade = g.Sum(c => c.Quantidade),
                    TotalValorUnitario = g.Sum(c => c.ValorUnitario)
                }).ToListAsync();

            if (ListProdutos == null)
            {

                RecarregarLista();
                await Shell.Current.DisplayAlert("Produto não encontrado", "", "Ok");
                return;
            }

            ListaProdutosCarrossel = new();

            foreach (var elem in ListProdutos)
            {
                if (ListaProdutosCarrossel.Count == 0)
                {
                    ProdutoSelected = elem;

                }
                ListaProdutosCarrossel.Add(elem);
            }
        }

        partial void OnProdutoSelectedChanged(ProdutosModel? oldValue, ProdutosModel newValue)
        {
            if (newValue != null)
            {
                NomeProduto = newValue.Name;
                TextValor = newValue.ValorVenda;

            }
        }

        partial void OnTextquantidadeChanged(int oldValue, int newValue)
        {
            if (newValue != 0)
            {
                TextValor = ProdutoSelected.ValorVenda * newValue;
            }
        }

        [RelayCommand]
        async Task GuardarVenda()
        {
            if (ProdutoSelected is null)
            {

                await Shell.Current.DisplayAlert("Produto Não Selecionado", "", "Ok");
                return;
            }

            if (Textquantidade <= 0)
            {
                await Shell.Current.DisplayAlert("Valor da quantidade não informado", "", "Ok");
                return;
            }

            if (TextValor <= 0)
            {
                await Shell.Current.DisplayAlert("Valor do produto não informado", "", "Ok");
                return;
            }

            var ProdutoAlterado = await _produtosContext.ProdutosDb.FirstOrDefaultAsync(v => v.Name == ProdutoSelected.Name);

            if (ProdutoAlterado == null)
            {
                await Shell.Current.DisplayAlert("Produto não encontrado", "", "Ok");
                return;
            }

            //var vendaParaAlterar = await _produtosContext.ProdutosDbCompras.
            //    FirstOrDefaultAsync(v => v.Produto == ProdutoAlterado && v.Quantidade > Textquantidade);
            var vendaParaAlterar = await _produtosContext.ProdutosDbCompras.
                FirstOrDefaultAsync(v => v.PrdodutosId == ProdutoAlterado.Id && v.Quantidade >= Textquantidade);

            if (vendaParaAlterar == null)
            {
                await Shell.Current.DisplayAlert("Estoque Esgotado", "", "Ok");
                return;
            }

            _produtosContext.ProdutosDbVendidos.Add(
                new ProdutosVendidos
                {
                    Produto = ProdutoAlterado,
                    DataVenda = DateTime.Now,
                    ProdutosId = ProdutoAlterado.Id,
                    QuantidadaVendido = Textquantidade,
                    Valor = TextValor
                }
                );

            vendaParaAlterar.Quantidade = vendaParaAlterar.Quantidade - Textquantidade;

            await _produtosContext.SaveChangesAsync();
            await _produtosContext.SaveChangesAsync();
            bool result = await Shell.Current.DisplayAlert("Continuar Vendendo?", "", "Sim", "Não");

            if (!result)
            {
                await Shell.Current.GoToAsync($"//{nameof(MainPage)}");
            }
            else
            {
                RecarregarLista();
            }
        }

        [RelayCommand]
        async Task EditarProduto(Produtos produtos)
        {
            await Shell.Current.GoToAsync($"{nameof(EditarProdutoPage)}?id={produtos.Id}");
        }

        [RelayCommand]
        async Task GoToProdutos()
        {
            await Shell.Current.GoToAsync(nameof(ProdutosPage));
        }

        [RelayCommand]
        async Task EliminarProduto(Produtos produtos)
        {
            var response = await Shell.Current.DisplayAlert("Eliminar Produto", $"Tem certeza que deseja eliminar {produtos.Name}?", "Sim", "Cancelar");

            if (response)
            {
                try
                {
                    // 1. ✅ CORREÇÃO: Usar 'await' para obter o objeto Produtos do DB
                    var produtoDelete = await _produtosContext.ProdutosDb.FirstOrDefaultAsync(p => p.Id == produtos.Id);

                    if (produtoDelete != null)
                    {
                        // 2. ✅ CORREÇÃO: Remove o objeto de Produtos (que agora é o tipo correto)
                        _produtosContext.ProdutosDb.Remove(produtoDelete);

                        // 3. Salva as mudanças no banco de dados
                        await _produtosContext.SaveChangesAsync();

                        // 4. ✅ ADIÇÃO ESSENCIAL: Remove da lista na UI (supondo que a lista se chama ListaProdutosCarrossel)
                        //ListaProdutosCarrossel.Remove(produtos);
                    }
                }
                catch (Exception ex)
                {
                    // 5. ✅ ADIÇÃO: Trata o erro (muitas vezes, restrição de chave estrangeira)
                    await Shell.Current.DisplayAlert("Erro de Exclusão",
                        $"Não foi possível eliminar o produto. Verifique se ele está sendo usado em alguma venda.- Erro {ex}",
                        "Ok");
                }
            }
        }
    }
}
