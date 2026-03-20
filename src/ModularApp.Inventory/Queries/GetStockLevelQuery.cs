namespace ModularApp.Inventory.Queries;

public sealed record GetStockLevelQuery(string Sku);

public sealed record StockLevelDto(
    string Sku,
    string ProductName,
    int Available,
    int ReorderThreshold,
    bool NeedsReorder);
