using ModularApp.Common;
using ModularApp.Domain.Inventory;

namespace ModularApp.Inventory;

public interface IProductRepository : IRepository<Product, ProductId>
{
    Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetLowStockAsync(CancellationToken cancellationToken = default);
}
