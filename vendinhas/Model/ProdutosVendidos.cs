using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vendinhas.Data
{
    public class ProdutosVendidos
    {
        [Key]
        public int Id { get; set; }
        public decimal Valor { get; set; }
        public decimal Desconto { get; set; }
        public int QuantidadaVendido { get; set; }
        public DateTime DataVenda { get; set; }
        public int ProdutosId { get; set; }

        [ForeignKey("ProdutosId")]
        public virtual Produtos? Produto { get; set; }
    }
}
