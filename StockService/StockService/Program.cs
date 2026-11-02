using Microsoft.EntityFrameworkCore;
using MassTransit;
using Shared.Events;
using Shared.Settings;
using Swashbuckle.AspNetCore;
using StockService.Consumers;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddMassTransit(cfg => {

    cfg.AddConsumer<OrderCreatedEventConsumer>();

    cfg.UsingRabbitMq((context, config) => {
        config.Host(builder.Configuration.GetConnectionString("RabbitMqConnectionString"));
        config.ReceiveEndpoint(RabbitMQSettings.Payment_OrderCreatedEventQueue, e =>
        {
            e.ConfigureConsumer<OrderCreatedEventConsumer>(context);
        });
    });
});

builder.Services.AddDbContext<StockService.Models.StockServiceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("StockServiceConnectionString")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); 
}



app.Run();