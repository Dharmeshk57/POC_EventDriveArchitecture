using MassTransit;
using Contracts.Events;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<OrderPlacedInventoryConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ReceiveEndpoint("inventory-queue", e =>
        {
            e.ConfigureConsumer<OrderPlacedInventoryConsumer>(context);
        });
    });
});

var host = builder.Build();
host.Run();