using ModularApp.Inventory.Commands;
using ModularApp.Inventory.Handlers;

namespace ModularApp.WebApi.Endpoints;

public static class InventoryEndpoints
{
    public static RouteGroupBuilder MapInventoryEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/products", async (RegisterProductRequest request, RegisterProductHandler handler, CancellationToken ct) =>
        {
            var command = new RegisterProductCommand(request.Sku, request.Name, request.InitialQuantity, request.ReorderThreshold);
            var result = await handler.HandleAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/inventory/products/{result.Value!.Value}", result.Value) : Results.BadRequest(result.Error);
        });

        group.MapPost("/products/{id:guid}/deduct", async (Guid id, DeductStockRequest request, DeductStockHandler handler, CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(new DeductStockCommand(id, request.Quantity), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(result.Error);
        });

        return group;
    }
}

public record RegisterProductRequest(string Sku, string Name, int InitialQuantity, int ReorderThreshold);
public record DeductStockRequest(int Quantity);
