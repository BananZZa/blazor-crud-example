using System.Linq.Expressions;
using BlazorEx.Api.Abstractions;
using BlazorEx.Api.Models;

namespace BlazorEx.Api.Infrastructure;

public class OrderRepository : IOrderRepository
{
    public Task<List<OrderEntity>> GetAllAsync(CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<OrderEntity?> FirstOrDefaultAsync(Func<OrderEntity, bool> predicate, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<Task> AddAsync(OrderEntity newOrder, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task RemoveAsync(OrderEntity order, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}