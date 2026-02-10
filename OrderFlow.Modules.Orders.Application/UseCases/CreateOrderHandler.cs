using OrderFlow.Modules.Orders.Domain;
using OrderFlow.Modules.Orders.Application.Abstractions;

namespace OrderFlow.Modules.Orders.Application.UseCases;

public class CreateOrderHandler
{
	private readonly IOrderRepository _orderRepository;

	public CreateOrderHandler(IOrderRepository orderRepository)
	{
		_orderRepository = orderRepository;
	}

	public async Task<Guid> Handle(decimal amount, CancellationToken cancellationToken)
	{
		var order = new Order(amount);

		await _orderRepository.AddAsync(order, cancellationToken);

		return order.Id;
	}
}
