using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;
using SalesSystem.Infrastructure.Data;

namespace SalesSystem.Infrastructure.Repositories;

public class ProductsRepository : IProductsRepository
{
    private readonly SaleSystemDbContext _context;

    public ProductsRepository(SaleSystemDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Products>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);
    }

    public async Task<(List<Products> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.Products.AsNoTracking().OrderBy(p => p.Name);
        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, totalCount);
    }

    public async Task<Products?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Products.FindAsync([id], ct);
    }

    public async Task<Products> AddAsync(Products entity, CancellationToken ct = default)
    {
        _context.Products.Add(entity);
        return entity;
    }

    public Task UpdateAsync(Products entity, CancellationToken ct = default)
    {
        var entry = _context.Entry(entity);
        if (entry.State == EntityState.Detached)
            _context.Products.Update(entity);
        else
            entry.State = EntityState.Modified;
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var product = await _context.Products.FindAsync([id], ct);
        if (product != null)
            _context.Products.Remove(product);
    }
}
