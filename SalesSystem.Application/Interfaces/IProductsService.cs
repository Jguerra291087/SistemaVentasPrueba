using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Interfaces;

public interface IProductsService
{
    Task<IEnumerable<Products>> GetAllAsync(CancellationToken ct = default);
    Task<PagedResult<Products>> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);
    Task<Products?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Products> CreateAsync(string name, decimal price, int stock, string? imagePath, CancellationToken ct = default);
    Task UpdateAsync(Guid id, string name, decimal price, int stock, string? imagePath, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
