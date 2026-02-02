namespace SalesSystem.Application.Interfaces
{
    public interface IUnitOfWork
    {
        IProductsRepository Products { get; }
        ISalesRepository Sales { get; }
        IUsersRepository Users { get; }
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
