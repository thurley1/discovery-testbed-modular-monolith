using ModularApp.Common;
using ModularApp.Domain.Orders;
using ModularApp.Domain.Shared;
using ModularApp.Orders.Commands;

namespace ModularApp.Orders.Handlers;

public class PlaceOrderHandler
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PlaceOrderHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<OrderId>> HandleAsync(PlaceOrderCommand command, CancellationToken cancellationToken)
    {
        var order = Order.Create(command.CustomerName);

        foreach (var line in command.Lines)
        {
            var orderLine = OrderLine.Create(line.ProductSku, line.Quantity, new Money(line.UnitPrice, "USD"));
            order.AddLine(orderLine);
        }

        await _orderRepository.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<OrderId>.Success(order.Id);
    }
}
