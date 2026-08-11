using MassTransit;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<OrderPlacedPaymentConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        // Retry a faulted consumer with increasing delays before giving up.
        // Once retries are exhausted, MassTransit moves the message to the
        // "payment-queue_error" queue on RabbitMQ, which acts as the dead-letter queue.
        cfg.UseMessageRetry(r => r.Intervals(
            TimeSpan.FromSeconds(2),
            TimeSpan.FromSeconds(5),
            TimeSpan.FromSeconds(10)));

        cfg.ReceiveEndpoint("payment-queue", e =>
        {
            e.ConfigureConsumer<OrderPlacedPaymentConsumer>(context);
        });
    });
});

var host = builder.Build();
host.Run();