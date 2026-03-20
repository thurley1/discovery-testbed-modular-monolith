using ModularApp.Domain.Inventory;

namespace ModularApp.Inventory.Services;

public class InventoryAllocationService
{
    private readonly IProductRepository _productRepository;
    public int MaxAllocationPerRequest { get; } = 500;

    public InventoryAllocationService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> CanFulfillAsync(string sku, int quantity, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetBySkuAsync(sku, cancellationToken);
        if (product is null)
            return false;

        return product.QuantityOnHand >= quantity && quantity <= MaxAllocationPerRequest;
    }

    public bool IsValidQuantity(int quantity) => quantity > 0 && quantity <= MaxAllocationPerRequest;
}
