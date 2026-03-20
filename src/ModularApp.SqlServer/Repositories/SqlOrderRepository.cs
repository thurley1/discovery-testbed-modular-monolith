using ModularApp.Domain.Orders;

namespace ModularApp.SqlServer.Repositories;

public class SqlOrderRepository : IOrderRepository
{
    private readonly ModularAppDbContext _context;

    public SqlOrderRepository(ModularAppDbContext context)
    {
        _context = context;
    }

    public Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task AddAsync(Order entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Order entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(OrderId id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Order>> GetByCustomerAsync(string customerName, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Order>> GetByStatusAsync(OrderStatus status, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
