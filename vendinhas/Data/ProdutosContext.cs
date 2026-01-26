
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vendinhas.Model;

namespace Vendinhas.Data
{
    public partial class ProdutosContext:DbContext
    {
        public ProdutosContext( DbContextOptions<ProdutosContext> options):base(options)
        {

        }
        public DbSet<Produtos> ProdutosDb { get; set; }
        public DbSet<Pacotes> PacotesDb { get; set; }
        public DbSet<ProdutosVendidos> ProdutosDbVendidos { get; set; }
        public DbSet<ComprasEstoque> ProdutosDbCompras { get; set; }
        public DbSet<ProdutoEmpacotado> Empacotar { get; set; }


    }
}
