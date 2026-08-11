using Contracts.Events;
using MassTransit;

public class OrderPlacedFaultConsumer : IConsumer<Fault<OrderPlaced>>
{
    private readonly ILogger<OrderPlacedFaultConsumer> _logger;

    public OrderPlacedFaultConsumer(ILogger<OrderPlacedFaultConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<Fault<OrderPlaced>> context)
    {
        var order = context.Message.Message;
        var reason = context.Message.Exceptions.FirstOrDefault()?.Message;

        _logger.LogError(
            "[Inventory] Order {OrderId} ({ProductName}) exhausted all retries and was moved to the dead-letter queue. Reason: {Reason}",
            order.OrderId, order.ProductName, reason);

        return Task.CompletedTask;
    }
}
