using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Interfaces;

public interface ISalesService
{
    Task<Sales> CreateSaleAsync(IReadOnlyList<SaleItemInput> items, CancellationToken ct = default);
    Task<List<Sales>> GetSalesByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<PagedResult<Sales>> GetSalesByDateRangePagedAsync(DateTime from, DateTime to, int page, int pageSize, CancellationToken ct = default);
    Task<(int TotalCount, decimal TotalAmount)> GetSalesSummaryByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
}

public record SaleItemInput(Guid ProductId, int Quantity);
