using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Services;

public class ProductsServices : IProductsService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductsServices(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Products>> GetAllAsync(CancellationToken ct = default)
    {
        return await _unitOfWork.Products.GetAllAsync(ct);
    }

    public async Task<PagedResult<Products>> GetPagedAsync(int page, int pageSize, CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        var (items, totalCount) = await _unitOfWork.Products.GetPagedAsync(page, pageSize, ct);
        return new PagedResult<Products>(items, totalCount, page, pageSize);
    }

    public async Task<Products?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _unitOfWork.Products.GetByIdAsync(id, ct);
    }

    public async Task<Products> CreateAsync(string name, decimal price, int stock, string? imagePath, CancellationToken ct = default)
    {
        var product = new Products
        {
            Id = Guid.NewGuid(),
            Name = name,
            Price = price,
            Stock = stock,
            ImagePath = imagePath,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Products.AddAsync(product, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return product;
    }

    public async Task UpdateAsync(Guid id, string name, decimal price, int stock, string? imagePath, CancellationToken ct = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, ct);
        if (product == null)
            throw new InvalidOperationException($"No se encontró el producto con Id {id}.");

        product.Name = name;
        product.Price = price;
        product.Stock = stock;
        product.ImagePath = imagePath;
        product.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Products.UpdateAsync(product, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await _unitOfWork.Products.DeleteAsync(id, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}
