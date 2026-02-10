using OrderFlow.Modules.Orders.Domain;

namespace OrderFlow.Modules.Orders.Application.Abstractions;

public interface IOrderRepository
{
	Task AddAsync(Order order, CancellationToken cancellationToken);
	Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
	Task UpdateAsync(Order order, CancellationToken cancellationToken);
}
