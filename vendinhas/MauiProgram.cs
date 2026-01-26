using CommunityToolkit.Maui;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vendinhas.Data;
using Vendinhas.ViewModel;
using Vendinhas.ViewModel.ProdutosViewModelFolder;
using Vendinhas.Views;
using Vendinhas.Views.ProdutosPageFolder;

namespace Vendinhas
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            // --- Configuração Principal do MAUI ---
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseMauiCommunityToolkitCamera()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Views
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<MainViewModel>();

            builder.Services.AddTransient<AdicionarProdutoPage>();
            builder.Services.AddTransient<AdicionarProdutoViewModel>();

            builder.Services.AddTransient<ListaProdutosPage>();
            builder.Services.AddTransient<ListaProdutosViewModel>();

            builder.Services.AddSingleton<ProdutosPage>();
            builder.Services.AddSingleton<ProdutosPageViewModel>();

            builder.Services.AddTransient<RelatoriosPage>();
            builder.Services.AddTransient<RelatorioPageViewModel>();

            builder.Services.AddTransient<EditarProdutoPage>();
            builder.Services.AddTransient<EditarProdutosViewModel>();

            builder.Services.AddTransient<NovaVendaPage>();
            builder.Services.AddTransient<NovaVendaPageViewModel>();

            builder.Services.AddTransient<AdicionarProdutoStockPage>();
            builder.Services.AddTransient<AdicionarProdutoStockViewModel>();

            builder.Services.AddTransient<EstoqueProdutoPage>();
            builder.Services.AddTransient<EstoqueViewModelFolder>();

            builder.Services.AddTransient<DetalhesProdutoPage>();
            builder.Services.AddTransient<DetalhesProdutosViewModel>();

#if DEBUG
            builder.Logging.AddDebug();
#endif
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "vendas.db");

            builder.Services.AddDbContext<ProdutosContext>(options => options.UseSqlite($"Data Source={dbPath}"));

            var app = builder.Build();

            // 3. APLICAR MIGRAÇÕES NO STARTUP
            using (var scope = app.Services.CreateScope())
            {
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<ProdutosContext>();
                    dbContext.Database.MigrateAsync(); // Garante que o DB e tabelas existam.
                }
                catch (Exception)
                {

                }
            }

            return app;
        }
    }
}
