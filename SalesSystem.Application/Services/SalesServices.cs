using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Services;

public class SalesServices : ISalesService
{
    private readonly IUnitOfWork _unitOfWork;

    public SalesServices(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Sales> CreateSaleAsync(IReadOnlyList<SaleItemInput> items, CancellationToken ct = default)
    {
        if (items == null || items.Count == 0)
            throw new InvalidOperationException("La venta debe tener al menos un ítem.");

        var user = await _unitOfWork.Users.GetFirstAsync(ct);
        if (user == null)
            throw new InvalidOperationException("No hay usuarios en el sistema. Cree un usuario antes de registrar ventas.");

        var sale = new Sales
        {
            Id = Guid.NewGuid(),
            Date = DateTime.UtcNow,
            Total = 0,
            UserId = user.Id
        };

        foreach (var input in items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(input.ProductId, ct);
            if (product == null)
                throw new InvalidOperationException($"Producto con Id {input.ProductId} no encontrado.");
            if (!product.HasEnoughStock(input.Quantity))
                throw new InvalidOperationException($"Stock insuficiente para el producto \"{product.Name}\". Disponible: {product.Stock}.");

            product.UpdateStock(input.Quantity);
            await _unitOfWork.Products.UpdateAsync(product, ct);

            var unitPrice = product.Price;
            var lineTotal = unitPrice * input.Quantity;
            sale.Items.Add(new ItemSales
            {
                Id = Guid.NewGuid(),
                SaleId = sale.Id,
                ProductId = product.Id,
                Quantity = input.Quantity,
                UnitPrice = unitPrice,
                LineTotal = lineTotal
            });
        }

        sale.TotalSales();
        await _unitOfWork.Sales.AddAsync(sale, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return sale;
    }

    public async Task<List<Sales>> GetSalesByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        var (fromUtc, toUtc) = ToUtcRange(from, to);
        return await _unitOfWork.Sales.GetSalesByDateRangeAsync(fromUtc, toUtc, ct);
    }

    public async Task<PagedResult<Sales>> GetSalesByDateRangePagedAsync(DateTime from, DateTime to, int page, int pageSize, CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        var (fromUtc, toUtc) = ToUtcRange(from, to);
        var (items, totalCount) = await _unitOfWork.Sales.GetSalesByDateRangePagedAsync(fromUtc, toUtc, page, pageSize, ct);
        return new PagedResult<Sales>(items, totalCount, page, pageSize);
    }

    public async Task<(int TotalCount, decimal TotalAmount)> GetSalesSummaryByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        var (fromUtc, toUtc) = ToUtcRange(from, to);
        return await _unitOfWork.Sales.GetSalesSummaryByDateRangeAsync(fromUtc, toUtc, ct);
    }

    /// <summary>
    /// Convierte un rango de fechas (interpretado como hora local) a UTC para consultar ventas guardadas en UTC.
    /// </summary>
    private static (DateTime fromUtc, DateTime toUtc) ToUtcRange(DateTime from, DateTime to)
    {
        var fromLocal = DateTime.SpecifyKind(from, DateTimeKind.Local);
        var toLocal = DateTime.SpecifyKind(to, DateTimeKind.Local);
        return (TimeZoneInfo.ConvertTimeToUtc(fromLocal), TimeZoneInfo.ConvertTimeToUtc(toLocal));
    }
}
