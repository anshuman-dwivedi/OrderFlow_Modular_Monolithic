using OrderFlow.Modules.Orders.Application.Queries;
using OrderFlow.Modules.Orders.Application.UseCases;

namespace OrderFlow.Api.Endpoints;

public static class OrdersEndpoints
{
    public static IEndpointRouteBuilder MapOrdersEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/orders");

        // POST /orders
        group.MapPost("/", async (
            CreateOrderRequest request,
            CreateOrderHandler handler,
            CancellationToken cancellationToken) =>
        {
            var orderId = await handler.Handle(request.Amount, cancellationToken);
            return Results.Created($"/orders/{orderId}", new { OrderId = orderId });
        });

        // GET /orders/{id}
        group.MapGet("/{id:guid}", async (
            Guid id,
            GetOrderByIdHandler handler,
            CancellationToken cancellationToken) =>
        {
            var order = await handler.Handle(id, cancellationToken);

            if (order is null)
                return Results.NotFound();

            return Results.Ok(new
            {
                order.Id,
                order.Amount,
                order.Status,
                order.CreatedAt
            });
        });

        // POST /orders/{id}/pay
        group.MapPost("/{id:guid}/pay", async (
            Guid id,
            PayOrderHandler handler,
            CancellationToken cancellationToken) =>
        {
            await handler.Handle(id, cancellationToken);
            return Results.NoContent();
        });

        return app;
    }
}


public record CreateOrderRequest(decimal Amount);
