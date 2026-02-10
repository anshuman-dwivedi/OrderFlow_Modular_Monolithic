using Microsoft.EntityFrameworkCore;
using OrderFlow.Modules.Orders.Application.Abstractions;
using OrderFlow.Modules.Orders.Application.UseCases;
using OrderFlow.Modules.Orders.Infrastructure.Persistence;
using OrderFlow.Modules.Orders.Infrastructure.Repositories;
using OrderFlow.Modules.Orders.Application.Queries;
using OrderFlow.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<OrdersDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("OrdersDb"));
});

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<CreateOrderHandler>();
builder.Services.AddScoped<GetOrderByIdHandler>();
builder.Services.AddScoped<PayOrderHandler>();



var app = builder.Build();
app.MapOrdersEndpoints();
app.Run();
