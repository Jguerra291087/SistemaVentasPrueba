using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Interfaces
{
    public interface IProductsRepository
    {
        Task<IEnumerable<Products>> GetAllAsync(CancellationToken ct = default);
        Task<(List<Products> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);
        Task<Products?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Products> AddAsync(Products entity, CancellationToken ct = default);
        Task UpdateAsync(Products entity, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}
