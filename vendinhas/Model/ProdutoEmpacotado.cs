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
    public class ProdutoEmpacotado
    {
        [Key]
        public int Id { get; set; }
        public int PacoteId { get; set; }
        public int ProdutoId { get; set; }

        [ForeignKey(nameof(ProdutoId))]
        public virtual Produtos? Produto { get; set; }

        [ForeignKey(nameof(PacoteId))]
        public virtual Pacotes? Pacote { get; set; }
    }
}
