namespace ModularApp.Inventory.Commands;

public sealed record DeductStockCommand(Guid ProductId, int Quantity);
