using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vendinhas.Data;

namespace Vendinhas.Repositorio
{
    public interface RepositorioInterface:IDisposable
    {
        public ObservableCollection<Produtos> GetProdutos();
        public List<ProdutosVendidos> GetProdutos(Produtos produtos);
    }
}
