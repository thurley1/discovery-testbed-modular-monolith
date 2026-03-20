using ModularApp.Domain.Shared;

namespace ModularApp.Domain.Orders;

public class OrderLine
{
    public Guid Id { get; private set; }
    public string ProductSku { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; } = Money.Zero();
    public Money LineTotal => new(UnitPrice.Amount * Quantity, UnitPrice.Currency);

    public static OrderLine Create(string productSku, int quantity, Money unitPrice)
    {
        return new OrderLine
        {
            Id = Guid.NewGuid(),
            ProductSku = productSku,
            Quantity = quantity,
            UnitPrice = unitPrice
        };
    }
}
