using BlazorEx.Api.Models;

namespace BlazorEx.Api.Abstractions;

public interface IOrderRepository
{
    Task<List<OrderEntity>> GetAllAsync(CancellationToken ct = default);
    Task<OrderEntity?> FirstOrDefaultAsync(Func<OrderEntity, bool> predicate, CancellationToken ct = default);
    Task<Task> AddAsync(OrderEntity newOrder, CancellationToken ct = default);
    Task RemoveAsync(OrderEntity order, CancellationToken ct = default);
}