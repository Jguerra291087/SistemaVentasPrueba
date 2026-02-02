using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;
using SalesSystem.Infrastructure.Data;

namespace SalesSystem.Infrastructure.Repositories;

public class SalesRepository : ISalesRepository
{
    private readonly SaleSystemDbContext _context;

    public SalesRepository(SaleSystemDbContext context)
    {
        _context = context;
    }

    public async Task<Sales> AddAsync(Sales sale, CancellationToken ct = default)
    {
        _context.Sales.Add(sale);
        return await Task.FromResult(sale);
    }

    public async Task<Sales> CreateAsync(Sales sales, CancellationToken ct = default)
    {
        _context.Sales.Add(sales);
        return await Task.FromResult(sales);
    }

    public async Task<Sales?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Sales
            .Include(s => s.Items)
            .ThenInclude(i => i.Product)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, ct);
    }

    public async Task<List<Sales>> GetSalesByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        return await _context.Sales
            .Include(s => s.Items)
            .ThenInclude(i => i.Product)
            .AsNoTracking()
            .Where(s => s.Date >= from && s.Date <= to)
            .OrderByDescending(s => s.Date)
            .ToListAsync(ct);
    }

    public async Task<(List<Sales> Items, int TotalCount)> GetSalesByDateRangePagedAsync(DateTime from, DateTime to, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.Sales
            .Include(s => s.Items)
            .ThenInclude(i => i.Product)
            .AsNoTracking()
            .Where(s => s.Date >= from && s.Date <= to)
            .OrderByDescending(s => s.Date);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<(int TotalCount, decimal TotalAmount)> GetSalesSummaryByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        var query = _context.Sales.AsNoTracking().Where(s => s.Date >= from && s.Date <= to);
        var totalCount = await query.CountAsync(ct);
        var totalAmount = await query.SumAsync(s => s.Total, ct);
        return (totalCount, totalAmount);
    }
}
