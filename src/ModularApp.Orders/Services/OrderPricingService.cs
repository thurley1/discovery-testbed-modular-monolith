using ModularApp.Domain.Orders;
using ModularApp.Domain.Shared;

namespace ModularApp.Orders.Services;

public class OrderPricingService
{
    public decimal DiscountThreshold { get; } = 100m;
    public decimal DiscountPercentage { get; } = 0.10m;

    public Money CalculateTotal(IReadOnlyList<OrderLine> lines)
    {
        var total = Money.Zero();
        foreach (var line in lines)
        {
            total = total.Add(line.LineTotal);
        }

        if (total.Amount > DiscountThreshold)
        {
            var discount = new Money(total.Amount * DiscountPercentage, total.Currency);
            total = total.Subtract(discount);
        }

        return total;
    }
}
