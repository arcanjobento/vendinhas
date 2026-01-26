using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vendinhas.Model.ModelView
{
    public class ProdutosModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Foto { get; set; }
        public decimal TotalValor { get; set; }
        public decimal ValorVenda { get; set; }
        public decimal TotalValorUnitario { get; set; }
        public int TotalQuantidade { get; set; }
        public DateTime DataRegistro { get; set; } = DateTime.Now;
    }
}
