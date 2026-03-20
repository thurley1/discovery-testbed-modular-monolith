using ModularApp.Domain.Inventory;

namespace ModularApp.Inventory.Services;

public class StockMonitorService
{
    private readonly IProductRepository _productRepository;
    public int CheckIntervalMinutes { get; } = 30;

    public StockMonitorService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IReadOnlyList<StockLevel>> GetLowStockLevelsAsync(CancellationToken cancellationToken)
    {
        var lowStockProducts = await _productRepository.GetLowStockAsync(cancellationToken);

        return lowStockProducts
            .Select(p => new StockLevel(p.Sku, p.QuantityOnHand, 0, 0))
            .ToList();
    }
}
