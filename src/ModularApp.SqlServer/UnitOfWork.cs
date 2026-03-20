using ModularApp.Common;

namespace ModularApp.SqlServer;

public class UnitOfWork : IUnitOfWork
{
    private readonly ModularAppDbContext _context;

    public UnitOfWork(ModularAppDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
