using Contracts.Events;
using MassTransit;

public class OrderPlacedPaymentConsumer : IConsumer<OrderPlaced>
{
    private readonly ILogger<OrderPlacedPaymentConsumer> _logger;

    public OrderPlacedPaymentConsumer(ILogger<OrderPlacedPaymentConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<OrderPlaced> context)
    {
        _logger.LogInformation("[Payment] Processing order {OrderId}", context.Message.OrderId);
        return Task.CompletedTask;
    }
}
