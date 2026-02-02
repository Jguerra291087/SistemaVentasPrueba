using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Interfaces;

public interface ISalesRepository
{
    Task<Sales> CreateAsync(Sales sales, CancellationToken ct = default);
    Task<List<Sales>> GetSalesByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<(List<Sales> Items, int TotalCount)> GetSalesByDateRangePagedAsync(DateTime from, DateTime to, int page, int pageSize, CancellationToken ct = default);
    Task<(int TotalCount, decimal TotalAmount)> GetSalesSummaryByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<Sales?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Sales> AddAsync(Sales sale, CancellationToken ct = default);
}
