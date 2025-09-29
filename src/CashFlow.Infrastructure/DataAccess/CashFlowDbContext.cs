using CashFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Infrastructure.DataAccess;
public class CashFlowDbContext : DbContext
{
    // Acesso a tabela de despesas
    public DbSet<Expense> Expenses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString = "Server=localhost;Database=cashflowdb;Uid=admin;Pwd=senha_forte;";
        var version = new Version(8, 0, 41); // VERSÃO DO SERVIDOR MySQL
        var serverVersion = new MySqlServerVersion(version);
        // Configuração do banco de dados
        optionsBuilder.UseMySql(connectionString, serverVersion);
    }
}
