using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SalesSystem.Infrastructure.Data;

/// <summary>
/// Fábrica de diseño para crear el DbContext en tiempo de diseño (migraciones).
/// Permite ejecutar dotnet ef sin depender del proyecto WinForms ni de la API.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<SaleSystemDbContext>
{
    public SaleSystemDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SaleSystemDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=localhost\\SQLEXPRESS;Database=SalesSystem;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;");

        return new SaleSystemDbContext(optionsBuilder.Options);
    }
}