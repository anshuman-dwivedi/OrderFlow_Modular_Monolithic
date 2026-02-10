using OrderFlow.Modules.Orders.Application.Abstractions;
using OrderFlow.Modules.Orders.Domain;

namespace OrderFlow.Modules.Orders.Application.Queries;

public class GetOrderByIdHandler
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderByIdHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<Order?> Handle(Guid orderId, CancellationToken cancellationToken)
    {
        return await _orderRepository.GetByIdAsync(orderId, cancellationToken);
    }
}
