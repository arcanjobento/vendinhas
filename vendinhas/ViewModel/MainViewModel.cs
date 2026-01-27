using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using Vendinhas.Data;
using Vendinhas.Model.ModelView;
using Vendinhas.Views;


namespace Vendinhas.ViewModel
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly ProdutosContext _produtoContext;


        [ObservableProperty]
        ObservableCollection<ProdutosMaisVendidos> listaProdutosVendidos;

        [ObservableProperty]
        List<ProdutosVendidos> listaProdutosTake;

        [ObservableProperty]
        decimal vendasDiária;

        [ObservableProperty]
        decimal vendasMensal;

        [ObservableProperty]
        DateTime hoje;

        [ObservableProperty]
        DateTime amanha;

        [ObservableProperty]
        int totalVendido;

        int CountDay = 0;

        public MainViewModel(ProdutosContext produtosContext)
        {
            _produtoContext = produtosContext;

            ListaProdutosVendidos = new();
            CarregarListaProdutosVendidos();
            VendasDoMes();

        }

        public async void CarregarListaProdutosVendidos()
        {
            await RecarregarLista();
            VendasDoMes();
        }

        public async Task RecarregarLista() {
            // Assumindo que você tem acesso ao DbContext chamado '_produtoContext'

            // O tipo de retorno será uma lista de um novo objeto anônimo,
            // pois o resultado é um resumo (Total Vendido) e não a entidade original.
            var ProdutosMVendidos = await _produtoContext.ProdutosDbVendidos.Include(v => v.Produto).GroupBy(v => v.ProdutosId).Select(g => new
                {
                ProdutoId = g.Key,
                NomeDoProduto = g.First().Produto!.Name,
                FotoProduto = g.First().Produto!.Foto,
                QuantidadeTotal = g.Sum(v => v.QuantidadaVendido),
                ValorTotal = g.Sum(v => v.Valor)
                }).Take(10).ToListAsync();

            var ProdutosMaisVendidos = ProdutosMVendidos.OrderByDescending(g => g.ValorTotal).ToList();

            ListaProdutosVendidos.Clear();

            if (ProdutosMaisVendidos is null)
                return;

            int Count = 1;
            foreach (var elem in ProdutosMaisVendidos)
            {

                ListaProdutosVendidos.Add(
                    new ProdutosMaisVendidos() { 
                        Id=Count,
                        Nome = elem.NomeDoProduto,
                        Foto = elem.FotoProduto,
                        QunatidadeVendido = elem.QuantidadeTotal,
                        ValorTotalVendas = elem.ValorTotal,
                    }
                    );
            }
        
        }

        [RelayCommand]
        async Task CallVendasDiaPlus()
        {
            CountDay++;

             await VendasDoMes();
        }

        [RelayCommand]
        async Task CallVendasDiaLess()
        {
            CountDay--;

            await VendasDoMes();
        }

        async Task VendasDoMes() // Alterei o nome da função para maior clareza
        {
            // A. Define o ponto de partida para o 1º dia do mês atual
            // Isso garante que AddMonths() funcione corretamente a partir do início do período.
            DateTime primeiroDiaMesAtual = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            // B. Define o intervalo
            DateTime inicioDoMes = primeiroDiaMesAtual.AddMonths(CountDay);
            DateTime inicioDoProximoMes = primeiroDiaMesAtual.AddMonths(CountDay + 1);
            Hoje = inicioDoMes;
            Amanha = inicioDoProximoMes;

            // C. OTIMIZAÇÃO: Deixa o banco de dados fazer a soma (GroupBy + Select)
            var VendasConsolidadas = await _produtoContext.ProdutosDbVendidos
                .Where(v => v.DataVenda >= inicioDoMes && v.DataVenda < inicioDoProximoMes)
                .GroupBy(v => 1) // Agrupa tudo em um único resultado
                .Select(g => new
                {
                    TotalMensalVendido = g.Sum(v => v.Valor),
                    QuantidadaeTotalVendido = g.Sum(v => v.QuantidadaVendido)
                })
                .FirstOrDefaultAsync(); // Pega o único resultado

            // D. Atribui o resultado
            if (VendasConsolidadas != null)
            {
                VendasDiária = VendasConsolidadas.TotalMensalVendido;
                TotalVendido = VendasConsolidadas.QuantidadaeTotalVendido;
            }
            else
            {
                // Se não houver vendas
                VendasDiária = 0;
                TotalVendido = 0;
            }
        }
        [RelayCommand]
        async Task GoToAdicionarProdutoPage()
        {
            await Shell.Current.GoToAsync(nameof(NovaVendaPage));
        }
        [RelayCommand]
        async Task GoToListarProdutoPage()
        {
            await Shell.Current.GoToAsync(nameof(ListaProdutosPage));
        }

    }
}
