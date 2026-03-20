using ModularApp.Domain.Shared;

namespace ModularApp.Domain.Inventory;

public class Product : EntityBase<ProductId>
{
    public string Sku { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public int QuantityOnHand { get; private set; }
    public int ReorderThreshold { get; private set; }

    private Product() { }

    public static Product Create(string sku, string name, int initialQuantity, int reorderThreshold)
    {
        return new Product
        {
            Id = ProductId.New(),
            Sku = sku,
            Name = name,
            QuantityOnHand = initialQuantity,
            ReorderThreshold = reorderThreshold,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Deduct(int quantity)
    {
        if (quantity > QuantityOnHand)
            throw new InvalidOperationException("Insufficient stock.");
        QuantityOnHand -= quantity;
        MarkUpdated();
    }

    public bool NeedsReorder() => QuantityOnHand <= ReorderThreshold;
}
