using MassTransit;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<OrderPlacedEmailConsumer>();
    x.AddConsumer<InventoryUpdatedConsumer>();
    x.AddConsumer<OutOfStockConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        // Retry a faulted consumer with increasing delays before giving up.
        // Once retries are exhausted, MassTransit moves the message to the matching
        // "<queue>_error" queue on RabbitMQ, which acts as the dead-letter queue.
        cfg.UseMessageRetry(r => r.Intervals(
            TimeSpan.FromSeconds(2),
            TimeSpan.FromSeconds(5),
            TimeSpan.FromSeconds(10)));

        cfg.ReceiveEndpoint("email-queue", e =>
        {
            e.ConfigureConsumer<OrderPlacedEmailConsumer>(context);
        });
        cfg.ReceiveEndpoint("inventory-updated-queue", e =>
        {
            e.ConfigureConsumer<InventoryUpdatedConsumer>(context);
        });

        cfg.ReceiveEndpoint("outofstock-queue", e =>
        {
            e.ConfigureConsumer<OutOfStockConsumer>(context);
        });
    });
});

var host = builder.Build();
host.Run();