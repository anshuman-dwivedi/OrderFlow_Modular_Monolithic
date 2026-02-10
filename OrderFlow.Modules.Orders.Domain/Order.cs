namespace OrderFlow.Modules.Orders.Domain;

public class Order
{
    public Guid Id { get; private set; }
    public decimal Amount { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Order() { }

    public Order(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Order amount must be greater than zero");

        Id = Guid.NewGuid();
        Amount = amount;
        Status = OrderStatus.Created;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsPaid()
    {
        if (Status == OrderStatus.Paid)
            throw new InvalidOperationException("Order is already paid");

        Status = OrderStatus.Paid;
    }
    public void Pay()
    {
        if (Status != OrderStatus.Created)
            throw new InvalidOperationException("Only created orders can be paid.");

        Status = OrderStatus.Paid;
    }

}
