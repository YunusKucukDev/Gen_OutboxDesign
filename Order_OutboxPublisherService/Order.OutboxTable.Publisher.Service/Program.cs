using MassTransit;
using Order.OutboxTable.Publisher.Service;
using Order.OutboxTable.Publisher.Service.Jobs;
using Quartz;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(cfg =>
{
    cfg.UsingRabbitMq((context, config) => {
        config.Host(builder.Configuration.GetConnectionString("RabbitMqConnectionString"));
    });
});

builder.Services.AddQuartz(configure =>
{
    JobKey key = new JobKey("OrderOutboxPublishJob");
    TriggerKey triggerKey = new TriggerKey("OrderOutboxPublishJob-trigger");

    configure.AddJob<OrderOutboxPublishJob>(opt =>
        opt.WithIdentity(key));

    configure.AddTrigger(opt =>
        opt.ForJob(key)
            .WithIdentity(triggerKey)
            .StartAt(DateTime.UtcNow)
            .WithSimpleSchedule(x => x.WithIntervalInSeconds(5).RepeatForever()));
});

builder.Services.AddQuartzHostedService(opt => opt.WaitForJobsToComplete = true);

var host = builder.Build();
host.Run();
