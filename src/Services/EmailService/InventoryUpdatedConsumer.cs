using MassTransit;
using Contracts.Events;

public class InventoryUpdatedConsumer : IConsumer<InventoryUpdated>
{
    private readonly ILogger<InventoryUpdatedConsumer> _logger;

    public InventoryUpdatedConsumer(ILogger<InventoryUpdatedConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<InventoryUpdated> context)
    {
        _logger.LogInformation("[Email] Stock confirmed for Order {OrderId}", context.Message.OrderId);
        return Task.CompletedTask;
    }
}
