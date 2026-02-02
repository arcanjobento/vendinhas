
using Vendinhas.Views;
using Vendinhas.Views.ProdutosPageFolder;

namespace Vendinhas
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(ListaProdutosPage), typeof(ListaProdutosPage));
            Routing.RegisterRoute(nameof(EditarProdutoPage), typeof(EditarProdutoPage));
            Routing.RegisterRoute(nameof(NovaVendaPage), typeof(NovaVendaPage));
            Routing.RegisterRoute(nameof(AdicionarProdutoStockPage), typeof(AdicionarProdutoStockPage));
            Routing.RegisterRoute(nameof(DetalhesProdutoPage), typeof(DetalhesProdutoPage));
            Routing.RegisterRoute(nameof(AdicionarProdutoPage), typeof(AdicionarProdutoPage));
            Routing.RegisterRoute(nameof(ProdutosPage), typeof(ProdutosPage));
        }
    }
}
