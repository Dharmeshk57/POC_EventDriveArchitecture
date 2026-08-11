using MassTransit;
using Contracts.Events;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<OrderPlacedInventoryConsumer>();
    x.AddConsumer<OrderPlacedFaultConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        // Retry a faulted consumer with increasing delays before giving up.
        // Once retries are exhausted, MassTransit moves the message to the
        // "inventory-queue_error" queue on RabbitMQ, which acts as the dead-letter queue.
        cfg.UseMessageRetry(r => r.Intervals(
            TimeSpan.FromSeconds(2),
            TimeSpan.FromSeconds(5),
            TimeSpan.FromSeconds(10)));

        cfg.ReceiveEndpoint("inventory-queue", e =>
        {
            e.ConfigureConsumer<OrderPlacedInventoryConsumer>(context);
        });

        // Observes messages that exhausted all retries and were moved to the dead-letter queue.
        cfg.ReceiveEndpoint("inventory-queue-faults", e =>
        {
            e.ConfigureConsumer<OrderPlacedFaultConsumer>(context);
        });
    });
});

var host = builder.Build();
host.Run();