using ModularApp.SqlServer.Data;

namespace ModularApp.SqlServer;

public class ModularAppDbContext
{
    public string ConnectionString { get; }
    public string Schema { get; } = "modularapp";

    public ModularAppDbContext(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public object Orders { get; set; } = null!;
    public object OrderLines { get; set; } = null!;
    public object Products { get; set; } = null!;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(0);
    }
}
