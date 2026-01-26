using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vendinhas.Data;

namespace Vendinhas.ViewModel.ProdutosViewModelFolder
{
    public partial class EstoqueViewModelFolder : ObservableObject
    {
        private readonly ProdutosContext _produtosContext;

        [ObservableProperty]
        ObservableCollection<Produtos> listaProdutos;

        public EstoqueViewModelFolder(ProdutosContext produtosContext)
        {
            _produtosContext = produtosContext;
            ListaProdutos = new();
        }

        public void Carregar()
        {
            CarregarProdutos();
        }

        [RelayCommand]
        async Task CarregarProdutos()
        {
            var produtos = await _produtosContext.ProdutosDb.ToListAsync();

            if (produtos.Count() == 0)
            {
                return;
            }

            foreach(var prod in produtos)
            {
                ListaProdutos.Add(prod);
            }

        }
    }
}
