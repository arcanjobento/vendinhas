using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vendinhas.Model.ModelView
{
    public class ProdutosMaisVendidos
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Foto { get; set; }
        public int QunatidadeVendido { get; set; }
        public decimal ValorTotalVendas { get; set; }
        public DateTime DataVenda { get; set; }
    }
}
