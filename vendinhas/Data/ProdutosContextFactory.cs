// Nome do arquivo: ProdutosContextFactory.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Vendinhas.Data; // Certifique-se que o namespace está correto

// Esta classe é apenas para as ferramentas de migração do EF Core
public class ProdutosContextFactory : IDesignTimeDbContextFactory<ProdutosContext>
{
    public ProdutosContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ProdutosContext>();

        optionsBuilder.UseSqlite("Data Source=vendas.db");

        return new ProdutosContext(optionsBuilder.Options);
    }
}
