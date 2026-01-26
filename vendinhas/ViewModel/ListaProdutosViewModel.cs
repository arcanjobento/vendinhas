using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vendinhas.Data;
using Vendinhas.Model.ModelView;

namespace Vendinhas.ViewModel
{
    public partial class ListaProdutosViewModel:ObservableObject
    {
        private readonly ProdutosContext _produtosContext;

        [ObservableProperty]
        ObservableCollection<ProdutosMaisVendidos> listaProdutos;

        [ObservableProperty]
        List<ProdutosVendidos> listaProdutosTake;
        public ListaProdutosViewModel(ProdutosContext produtosContext)
        {
            _produtosContext = produtosContext;

            ListaProdutos = new();
            RecarregarLista();

        }

        public void RecarregarLista()
        {
            Task.Run(async () => { await CarregarLista(); });
        }

        public async Task CarregarLista()
        {

            ListaProdutosTake = await _produtosContext.ProdutosDbVendidos.OrderByDescending(p=>p.DataVenda).ToListAsync();
            ListaProdutos.Clear();

            if (ListaProdutosTake is null)
                return;

            foreach (var elem in ListaProdutosTake)
            {
                var produtoV = await _produtosContext.ProdutosDb.Where(p => elem.ProdutosId == p.Id).FirstOrDefaultAsync();
                if (produtoV is null)
                    continue;

                ListaProdutos.Add(new ProdutosMaisVendidos
                {
                    Nome = produtoV.Name,
                    Foto = produtoV.Foto,
                    QunatidadeVendido= elem.QuantidadaVendido,
                    ValorTotalVendas = elem.Valor,
                    DataVenda = elem.DataVenda

                });
            }

        }
    }
}
