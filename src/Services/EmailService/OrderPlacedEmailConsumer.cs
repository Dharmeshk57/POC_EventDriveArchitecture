using Contracts.Events;
using MassTransit;

public class OrderPlacedEmailConsumer : IConsumer<OrderPlaced>
{
    private readonly ILogger<OrderPlacedEmailConsumer> _logger;

    public OrderPlacedEmailConsumer(ILogger<OrderPlacedEmailConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<OrderPlaced> context)
    {
        _logger.LogInformation("[Email] Order {OrderId}", context.Message.OrderId);
        return Task.CompletedTask;
    }
}
