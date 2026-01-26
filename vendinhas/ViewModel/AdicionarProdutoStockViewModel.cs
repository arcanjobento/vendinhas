using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vendinhas.Data;
using Vendinhas.Model;

namespace Vendinhas.ViewModel
{
    [QueryProperty(nameof(IdProduto), "id")]
    public partial class AdicionarProdutoStockViewModel:ObservableObject
    {
        private readonly ProdutosContext _produtosContext;

        [ObservableProperty]
        int idProduto;


        [ObservableProperty]
        Produtos produto;

        [ObservableProperty]
        DateTime dataReggistroProduto = DateTime.Now;
        [ObservableProperty]
        decimal valor;
        [ObservableProperty]
        decimal valorUnitario;
        [ObservableProperty]
        decimal valorVenda;
        [ObservableProperty]
        int quantidade;

        [ObservableProperty]
        string infoLucro;

        [ObservableProperty]
        string infoLucroColor;

        public AdicionarProdutoStockViewModel(ProdutosContext produtosContext)
        {
            _produtosContext = produtosContext;
        }

        partial void OnIdProdutoChanged(int oldValue, int newValue)
        {
            Carregar();
        }

        async void Carregar()
        {
            var produto = await _produtosContext.ProdutosDb.FirstOrDefaultAsync(p => p.Id == IdProduto);
            if (produto != null)
            {
                Produto = produto;
            }
            else
            {
                await Shell.Current.DisplayAlert("Produto Não Encontrado.", "", "Ok");
                await Shell.Current.GoToAsync("..");
            }
        }
        partial void OnValorChanged(decimal oldValue, decimal newValue)
        {
            if (newValue != 0)
            {
                ValorUnitario = newValue * Quantidade;
            }
        }
        partial void OnQuantidadeChanged(int oldValue, int newValue)
        {
            if (newValue != 0)
            {
                ValorUnitario = newValue * Valor;
            }
        }
        partial void OnValorVendaChanged(decimal oldValue, decimal newValue)
        {
            if (newValue != 0)
            {
                ValorVendaCheck(newValue);
            }
        }
        async void ValorVendaCheck(decimal newValue)
        {
            try
            {
                if (newValue > Valor)
                {
                    if ((Convert.ToInt32((newValue - Valor) * 100 / newValue)) > 10)
                    {

                        InfoLucro = $"O seu Lucro positivo é de {newValue - Valor} Kz \n({Convert.ToInt32((newValue - Valor) * 100 / newValue)})%";
                        InfoLucroColor = "Green";
                    }
                    else
                    {
                        InfoLucro = $"O seu Lucro é de {newValue - Valor} Kz \n({Convert.ToInt32((newValue - Valor) * 100 / newValue)})% \nAconselhamos a rever";
                        InfoLucroColor = "Black";
                    }

                }
                else if (newValue == Valor)
                {
                    InfoLucro = "Este seu Negócio não Terá Lucro";
                    InfoLucroColor = "DarkOrange";
                }
                else
                {

                    InfoLucro = $"Lucro Negativo \nTotal Perdido  {(Valor - newValue) * Quantidade} Kz";
                    InfoLucroColor = "Red";
                }

            }
            catch (Exception error)
            {
                await Shell.Current.DisplayAlert("Algo Falhou!", $"{error.Message}", "Ok");
            }

        }

        [RelayCommand]
        async Task AdicionarProduos()
        {
            if (ValorVenda == 0)
            {
                await Shell.Current.DisplayAlert("Valor da venda", "Informe o Valor Da Venda e tente novamente!", "Ok");
                return;
            }
            try
            {
                await _produtosContext.ProdutosDbCompras.AddAsync(new ComprasEstoque
                {
                    Valor = Valor,
                    ValorUnitario = ValorUnitario,
                    ValorVenda = ValorVenda,
                    Quantidade = Quantidade,
                    DataRegistro = DataReggistroProduto,
                    Produto = Produto,
                    PrdodutosId= Produto.Id
                });
                await _produtosContext.SaveChangesAsync();

                await Shell.Current.GoToAsync("..");

            }
            catch (Exception error)
            {
                string mensagemErroDetalhada = error.Message;

                // Tenta buscar a exceção interna (que contém o erro SQLite)
                if (error.InnerException != null)
                {
                    mensagemErroDetalhada = error.InnerException.Message;
                }

                await Shell.Current.DisplayAlert("Erro de Cadastro", $"Não foi Possível Cadastrar o produto. Erro: {mensagemErroDetalhada}", "Ok");
            }
        }
    }
}
