namespace ModularApp.Domain.Inventory;

public sealed record ProductId(Guid Value)
{
    public static ProductId New() => new(Guid.NewGuid());
}
