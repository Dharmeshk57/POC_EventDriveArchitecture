using MassTransit;
using Contracts.Events;

public class OutOfStockConsumer : IConsumer<OutOfStock>
{
    private readonly ILogger<OutOfStockConsumer> _logger;

    public OutOfStockConsumer(ILogger<OutOfStockConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<OutOfStock> context)
    {
        _logger.LogInformation("[Email] Out of stock notification for {ProductName}", context.Message.ProductName);
        return Task.CompletedTask;
    }
}
