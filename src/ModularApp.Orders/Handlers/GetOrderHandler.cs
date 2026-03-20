using ModularApp.Common;
using ModularApp.Domain.Orders;
using ModularApp.Orders.Queries;

namespace ModularApp.Orders.Handlers;

public class GetOrderHandler
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<Result<OrderDto>> HandleAsync(GetOrderQuery query, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(new OrderId(query.OrderId), cancellationToken);
        if (order is null)
            return Result<OrderDto>.Failure("Order not found.");

        var dto = new OrderDto(
            order.Id.Value,
            order.CustomerName,
            order.Status.ToString(),
            order.TotalAmount.Amount,
            order.CreatedAt);

        return Result<OrderDto>.Success(dto);
    }
}
