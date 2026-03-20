namespace ModularApp.Domain.Inventory;

public sealed record StockLevel(string Sku, int Available, int Reserved, int Incoming)
{
    public int NetAvailable => Available - Reserved;
    public bool IsLow(int threshold) => NetAvailable <= threshold;
}
