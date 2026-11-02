 using Microsoft.EntityFrameworkCore;
using OrderService.Model.Context;
using MassTransit;
using OrderService.ViewModel;
using OrderService.Model.Entities;
using Shared.Events;
using Shared.Settings;
using Swashbuckle.AspNetCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrderServiceConnectionString")));

builder.Services.AddMassTransit(cfg => {
    cfg.UsingRabbitMq((context, config) => {
        config.Host(builder.Configuration.GetConnectionString("RabbitMqConnectionString"));
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPost("create-order", async (OrderDbContext orderDbContext, CreateOrderVM createOrderVM, ISendEndpointProvider sendEndpointProvider) =>
{
    Order order = new()
    {
        BuyerId = createOrderVM.BuyerId,
        TotalPrice = createOrderVM.OrderItems.Sum(x => x.Quantity * x.Price),
        OrderItems = createOrderVM.OrderItems.Select(x => new OrderItem
        {
            ProductId = x.ProductId,
            Quantity = x.Quantity,
            Price = x.Price
        }).ToList()
    };

    await orderDbContext.Orders.AddAsync(order);
    await orderDbContext.SaveChangesAsync();

    OrderCreatedEvent orderCreatedEvent = new()
    {
        OrderId = order.OrderId,
        BuyerId = order.BuyerId,
        TotalPrice = order.TotalPrice,
        OrderItems = order.OrderItems.Select(x => new Shared.Events.OrderItemMessage
        {
            ProductId = x.ProductId,
            Quantity = x.Quantity,
            Price = x.Price
        }).ToList()
    };

    #region OutboxDesignPattern kullanýlmazsa
    //ISendEndpoint sendEndpoint = await sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{RabbitMQSettings.Payment_OrderCreatedEventQueue}"));

    //await sendEndpoint.Send(orderCreatedEvent);
    #endregion


    #region OutboxDesignPattern kullanýlýrsa
    OrderOutbox orderOutbox = new()
    {
        OccuredOn = DateTime.UtcNow,
        ProccessedDate = null,
        Payload = JsonSerializer.Serialize(orderCreatedEvent),
        Type = orderCreatedEvent.GetType().Name
    };

    await orderDbContext.OrderOutboxes.AddAsync(orderOutbox);
    await orderDbContext.SaveChangesAsync();
    #endregion


    return Results.Ok(new { message = "Order created successfully", orderId = order.OrderId });
});

app.Run();