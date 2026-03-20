using ModularApp.Domain.Orders;

namespace ModularApp.Orders.Services;

public class OrderValidationService
{
    public int MaxLinesPerOrder { get; } = 50;
    public int MaxQuantityPerLine { get; } = 1000;

    public (bool IsValid, string? Error) Validate(Order order)
    {
        if (string.IsNullOrWhiteSpace(order.CustomerName))
            return (false, "Customer name is required.");

        if (order.Lines.Count == 0)
            return (false, "Order must have at least one line.");

        if (order.Lines.Count > MaxLinesPerOrder)
            return (false, $"Order cannot have more than {MaxLinesPerOrder} lines.");

        return (true, null);
    }
}
