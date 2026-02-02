

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Vendinhas.Data;
using Vendinhas.Views;
using Microsoft.Maui.Controls.Internals;

namespace Vendinhas.ViewModel
{
    
    [QueryProperty(nameof(ProdutoId), "id")]
    public partial class DetalhesProdutosViewModel : ObservableObject
    {
        private readonly ProdutosContext _context; // Use readonly para o DbContext

        [ObservableProperty]
        int produtoId;
        [ObservableProperty]
        Produtos produto;

        [ObservableProperty]
        private int quantidadeTotalComprada;
        [ObservableProperty]
        private decimal valorTotalDeCompra;
        [ObservableProperty]
        private decimal valorMedioUnitario;
        [ObservableProperty]
        private decimal valorMedioVendaSugerido; // De acordo com ValorVenda de ComprasEstoque



        public DetalhesProdutosViewModel(ProdutosContext context)
        {

            _context = context;
        }

        //partial void OnProdutoIdChanged(int oldValue, int newValue)
        //{
        //    if(newValue != 0)
        //    {
        //        LoadProdutoDetails(newValue);
        //    }
        //}


        public async void RecarregarDetalhes()
        {

            if (ProdutoId != 0)
            {
                await LoadProdutoDetails(ProdutoId);
            }

        }

        [RelayCommand]
        private async Task LoadProdutoDetails(int id)
        {
            try
            {
                if (id == 0) return;

                Produto = await _context.ProdutosDb.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

                if (Produto != null)
                {
                    var estoqueDoProduto = await _context.ProdutosDbCompras
                        .Where(c => c.PrdodutosId == Produto.Id)
                        .ToListAsync();

                    if (estoqueDoProduto.Any())
                    {
                        QuantidadeTotalComprada = estoqueDoProduto.Sum(ce => ce.Quantidade);
                        ValorTotalDeCompra = estoqueDoProduto.Sum(ce => ce.Valor);
                        ValorMedioUnitario = (decimal)estoqueDoProduto.Average(ce => (double)ce.ValorUnitario);
                        ValorMedioVendaSugerido = (decimal)estoqueDoProduto.Average(ce => (double)ce.ValorVenda);
                    }
                    else
                    {
                        QuantidadeTotalComprada = 0;
                        ValorTotalDeCompra = 0;
                        ValorMedioUnitario = 0;
                        ValorMedioVendaSugerido = 0;
                    }
                }
            }
            catch (Exception error)
            {
                await Shell.Current.DisplayAlert("Erro", error.Message, "Ok");
            }

        }

        [RelayCommand]
        private async Task EstoqueProduto()
        {
            if (Produto == null) return;
            // Lógica para navegar para a página de edição do produto

            await Shell.Current.GoToAsync($"{nameof(AdicionarProdutoStockPage)}?id={Produto.Id}");
        }

        [RelayCommand]
        private async Task EditarProduto()
        {
            if (Produto == null) return;
            // Lógica para navegar para a página de edição do produto

            await Shell.Current.GoToAsync($"{nameof(EditarProdutoPage)}?id={Produto.Id}");
        }

        [RelayCommand]
        private async Task EliminarProduto()
        {
            if (Produto == null) return;

            bool confirmar = await Shell.Current.DisplayAlert("Confirmação",$"Deseja realmente eliminar o produto: {Produto.Name} e todo seu histórico de estoque?",
                "Sim",
                "Não");

            if (confirmar)
            {
                // 🛑 LÓGICA DE EXCLUSÃO DO BANCO DE DADOS AQUI
                _context.ProdutosDb.Remove(Produto);
                await _context.SaveChangesAsync(); 
                if (!string.IsNullOrEmpty(Produto.Foto) && File.Exists(Produto.Foto))
                {
                    File.Delete(Produto.Foto);
                    // AQUI o arquivo é permanentemente removido
                }
                await Shell.Current.DisplayAlert("Eliminado", $"Produto {Produto.Name} eliminado!", "OK");

                // Após a eliminação, você pode querer voltar para a página anterior
                await Shell.Current.GoToAsync("..");
            }
        }

    }
}

