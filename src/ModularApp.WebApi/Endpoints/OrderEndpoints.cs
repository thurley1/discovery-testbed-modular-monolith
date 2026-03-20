using ModularApp.Orders.Commands;
using ModularApp.Orders.Handlers;
using ModularApp.Orders.Queries;

namespace ModularApp.WebApi.Endpoints;

public static class OrderEndpoints
{
    public static RouteGroupBuilder MapOrderEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (PlaceOrderRequest request, PlaceOrderHandler handler, CancellationToken ct) =>
        {
            var command = new PlaceOrderCommand(request.CustomerName, request.Lines);
            var result = await handler.HandleAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/orders/{result.Value!.Value}", result.Value) : Results.BadRequest(result.Error);
        });

        group.MapPost("/{id:guid}/confirm", async (Guid id, ConfirmOrderHandler handler, CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(new ConfirmOrderCommand(id), ct);
            return result.IsSuccess ? Results.Ok() : Results.NotFound(result.Error);
        });

        group.MapGet("/{id:guid}", async (Guid id, GetOrderHandler handler, CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(new GetOrderQuery(id), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        });

        return group;
    }
}

public record PlaceOrderRequest(string CustomerName, List<OrderLineItem> Lines);
