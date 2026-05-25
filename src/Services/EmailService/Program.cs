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