using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vendinhas.Data;

namespace Vendinhas.Model
{
    public class ComprasEstoque
    {
        [Key]
        public int Id { get; set; }
        public decimal Valor { get; set; }
        public decimal ValorVenda { get; set; }
        public decimal ValorUnitario { get; set; }
        public int Quantidade { get; set; }
        public DateTime DataRegistro { get; set; } = DateTime.Now;
        public int PrdodutosId {get;set;}
        [ForeignKey(nameof(PrdodutosId))]
        public virtual Produtos? Produto { get; set; }
    }
}
