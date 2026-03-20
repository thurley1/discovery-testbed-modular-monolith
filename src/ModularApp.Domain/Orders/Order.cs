using ModularApp.Domain.Shared;

namespace ModularApp.Domain.Orders;

public class Order : EntityBase<OrderId>
{
    public string CustomerName { get; private set; } = string.Empty;
    public OrderStatus Status { get; private set; }
    public Money TotalAmount { get; private set; } = Money.Zero();
    public List<OrderLine> Lines { get; private set; } = [];

    private Order() { }

    public static Order Create(string customerName)
    {
        return new Order
        {
            Id = OrderId.New(),
            CustomerName = customerName,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void AddLine(OrderLine line)
    {
        Lines.Add(line);
        TotalAmount = TotalAmount.Add(line.LineTotal);
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be confirmed.");
        Status = OrderStatus.Confirmed;
        MarkUpdated();
    }
}
