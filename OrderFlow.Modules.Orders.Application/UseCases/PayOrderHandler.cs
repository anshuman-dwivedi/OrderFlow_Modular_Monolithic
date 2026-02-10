using OrderFlow.Modules.Orders.Application.Abstractions;

namespace OrderFlow.Modules.Orders.Application.UseCases;

public class PayOrderHandler
{
    private readonly IOrderRepository _orderRepository;

    public PayOrderHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task Handle(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);

        if (order is null)
            throw new InvalidOperationException("Order not found");

        order.Pay();

        await _orderRepository.UpdateAsync(order, cancellationToken);
    }
}
