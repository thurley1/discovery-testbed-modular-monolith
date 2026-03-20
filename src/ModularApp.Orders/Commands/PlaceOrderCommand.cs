namespace ModularApp.Orders.Commands;

public sealed record PlaceOrderCommand(
    string CustomerName,
    List<OrderLineItem> Lines);

public sealed record OrderLineItem(
    string ProductSku,
    int Quantity,
    decimal UnitPrice);
