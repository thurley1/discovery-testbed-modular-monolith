namespace ModularApp.Orders.Queries;

public sealed record GetOrderQuery(Guid OrderId);

public sealed record OrderDto(
    Guid Id,
    string CustomerName,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAt);
