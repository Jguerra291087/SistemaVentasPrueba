using SalesSystem.Application.Interfaces;
using SalesSystem.Infrastructure.Data;
using SalesSystem.Infrastructure.Resilience;

namespace SalesSystem.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly SaleSystemDbContext _context;
    private IProductsRepository? _products;
    private ISalesRepository? _sales;
    private IUsersRepository? _users;

    public UnitOfWork(SaleSystemDbContext context)
    {
        _context = context;
    }

    public IProductsRepository Products => _products ??= new ProductsRepository(_context);
    public ISalesRepository Sales => _sales ??= new SalesRepository(_context);
    public IUsersRepository Users => _users ??= new UsersRepository(_context);

    /// <summary>
    /// Persiste los cambios con reintentos ante errores transitorios (timeouts, conexión, etc.).
    /// </summary>
    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return await ResiliencePipelines.SaveChangesPipeline.ExecuteAsync(
            async cancellationToken => await _context.SaveChangesAsync(cancellationToken),
            ct);
    }
}
