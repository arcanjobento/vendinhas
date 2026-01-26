using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vendinhas.Data;
using Vendinhas.Model.ModelView;

namespace Vendinhas.ViewModel
{
    public partial class RelatorioPageViewModel
    {
        ProdutosContext _produtosContext;
        public RelatorioPageViewModel(ProdutosContext produtosContext) {
            _produtosContext = produtosContext;
        }
        public async Task  ObterQuantidadeDiariaAsync()
        {
            //Define o período(ex: últimos 30 dias)
            var trintaDiasAtras = DateTime.Today.AddDays(-30);

            var dadosAgrupados = await _produtosContext.ProdutosDbVendidos
                .Where(v => v.DataVenda >= trintaDiasAtras) // Filtra os últimos 30 dias
                .GroupBy(v => v.DataVenda.Date) // Agrupa por data (o dia é a chave)
                .Select(g => new QuantidadeVendidaPorDia // Projeta para o nosso Model
                {
                    Data = g.Key,
                    // 💡 Agregação da QUANTIDADE VENDIDA
                    QuantidadeTotal = g.Sum(v => v.QuantidadaVendido)
                })
                .OrderBy(r => r.Data).ToListAsync();
        }
    }
}
