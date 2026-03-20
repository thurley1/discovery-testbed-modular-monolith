using ModularApp.Domain.Inventory;
using ModularApp.Inventory;

namespace ModularApp.SqlServer.Repositories;

public class SqlProductRepository : IProductRepository
{
    private readonly ModularAppDbContext _context;

    public SqlProductRepository(ModularAppDbContext context)
    {
        _context = context;
    }

    public Task<Product?> GetByIdAsync(ProductId id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task AddAsync(Product entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Product entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(ProductId id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Product>> GetLowStockAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
