using MassTransit;
using MassTransit.Transports;
using Order.OutboxTable.Publisher.Service.Models.Entities;
using Quartz;
using Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Order.OutboxTable.Publisher.Service.Jobs
{
    public class OrderOutboxPublishJob : IJob
    {
        private readonly IPublishEndpoint _publishendpoint;

        public OrderOutboxPublishJob(IPublishEndpoint publishendpoint)
        {
            _publishendpoint = publishendpoint;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            if (OrderOutboxSinglentonDatabse.DataReaderState)
            {
                OrderOutboxSinglentonDatabse.DataReaderBusy();

                List<OrderOutbox> orderOutboxes = (await OrderOutboxSinglentonDatabse.QueryAsync<OrderOutbox>($@"SELECT * FROM OrderOutboxes WHERE ProccessedDate IS NULL ORDER BY OCCUREDON ASC")).ToList();

                foreach (var orderOutbox in orderOutboxes)
                {
                    if (orderOutbox.Type == nameof(OrderCreatedEvent))
                    {
                        OrderCreatedEvent orderCreatedEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(orderOutbox.Payload);
                        if (orderCreatedEvent != null)
                        {
                            await _publishendpoint.Publish(orderCreatedEvent);
                            OrderOutboxSinglentonDatabse.ExecuteAsync($"Update OrderOutboxes Set ProccessedDate = GETDATE() where ID = '{orderOutbox.Id}'");
                        }
                    }
                }

                OrderOutboxSinglentonDatabse.DataReaderReady();
                await Console.Out.WriteLineAsync("order outbox table checked");
            }
        }
    }
}
