using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Events;
using StockService.Models;
using System.Text.Json;

namespace StockService.Consumers
{
    public class OrderCreatedEventConsumer : IConsumer<OrderCreatedEvent>
    {

        private readonly StockServiceDbContext _dbContext;

        public OrderCreatedEventConsumer(StockServiceDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
           await _dbContext.OrderInboxes.AddAsync(new OrderInbox
            {
                Processed = false,
                Payload = System.Text.Json.JsonSerializer.Serialize(context.Message)
            });

            await _dbContext.SaveChangesAsync();

            List<OrderInbox> orderInboxes = await _dbContext.OrderInboxes.Where(x => x.Processed == false).ToListAsync();
            foreach (var orderInbox in orderInboxes)
            {
               OrderCreatedEvent orderCreatedEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(orderInbox.Payload);

                await Console.Out.WriteLineAsync($"OrderCreatedEvent received: OrderId={orderCreatedEvent.OrderId}, BuyerId={orderCreatedEvent.BuyerId}, TotalPrice={orderCreatedEvent.TotalPrice} siparişinin stok işlemleri tamamlandı ");

                orderInbox.Processed = true;
                await _dbContext.SaveChangesAsync();
            }

        }
    }
}
