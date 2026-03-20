namespace ModularApp.Inventory.Commands;

public sealed record RegisterProductCommand(
    string Sku,
    string Name,
    int InitialQuantity,
    int ReorderThreshold);
